using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PP.ServiceManager.Core.Exceptions;
using PP.ServiceManager.Core.Interfaces;
using PP.ServiceManager.Core.Models;
using System.ServiceProcess;

namespace PP.ServiceManager.Domain.Services;

public sealed class WindowsServiceManager(
    ILogger<WindowsServiceManager> logger,
    IOptionsMonitor<ServiceControlOptions> options,
    IServiceControllerFactory serviceFactory,
    IWindowsServiceProvider serviceProvider) : IServiceManager
{
    private readonly ServiceControlOptions _options = options.CurrentValue;

    public Task<ServiceOperationResult> RestartServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken)
        => Task.Run(() =>
        {
            EnsureExists(options.ServiceName);

            using IServiceController sc = serviceFactory.Create(options.ServiceName);

            if (sc.Status != ServiceControllerStatus.Stopped)
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(_options.OperationTimeoutSeconds));
                sc.Refresh();
            }

            if (sc.Status != ServiceControllerStatus.Stopped)
            {
                return Result("restart", sc.Status.ToString(), "Service did not stop within timeout.");
            }

            sc.Start();
            sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(_options.OperationTimeoutSeconds));
            sc.Refresh();

            return Result("restart", sc.Status.ToString(), sc.Status == ServiceControllerStatus.Running
                ? "Service restarted."
                : "Service did not reach Running state within timeout.");
        }, cancellationToken);

    public Task<ServiceOperationResult> StartServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken)
        => Task.Run(() =>
        {
            EnsureExists(options.ServiceName);

            using IServiceController sc = serviceFactory.Create(options.ServiceName);

            if ((sc.Status != ServiceControllerStatus.Running) &&
                (sc.Status != ServiceControllerStatus.StartPending))
            {
                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(options.OperationTimeoutSeconds));
                logger.LogInformation("Starting service: {name}", options.ServiceName);
            }

            return Result("start", sc.Status.ToString(), sc.Status == ServiceControllerStatus.Running
                ? "Service started."
                : "Service did not reach Running state within timeout.");
        }, cancellationToken);

    public Task<ServiceOperationResult> StopServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken)
        => Task.Run(() =>
        {
            EnsureExists(options.ServiceName);

            using IServiceController sc = serviceFactory.Create(options.ServiceName);

            if ((sc.Status != ServiceControllerStatus.Stopped) &&
                (sc.Status != ServiceControllerStatus.StopPending))
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(options.OperationTimeoutSeconds));
                logger.LogInformation("Stopping service: {name}", options.ServiceName);
            }

            return Result("stop", sc.Status.ToString(), sc.Status == ServiceControllerStatus.Stopped
                ? "Service stopped."
                : "Service did not reach Stopped state within timeout.");
        }, cancellationToken);

    private void EnsureExists(string serviceName)
    {
        bool exists = serviceProvider.GetServiceNames()
            .Any(name => string.Equals(name, serviceName, StringComparison.OrdinalIgnoreCase));

        if (!exists)
        {
            throw new ServiceNotFoundException(serviceName);
        }
    }

    private ServiceOperationResult Result(string action, string status, string message)
        => new()
        {
            ServiceName = _options.ServiceName,
            Action = action,
            Status = status,
            Message = message
        };
}