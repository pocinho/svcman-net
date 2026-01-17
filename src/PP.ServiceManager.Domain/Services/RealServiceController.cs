using PP.ServiceManager.Core.Interfaces;
using System.ServiceProcess;

namespace PP.ServiceManager.Domain.Services;

public sealed class RealServiceController(string serviceName) : IServiceController
{
    private readonly ServiceController _sc = new(serviceName);

    public ServiceControllerStatus Status => _sc.Status;
    public void Start() => _sc.Start();
    public void Stop() => _sc.Stop();
    public void WaitForStatus(ServiceControllerStatus status, TimeSpan timeout)
        => _sc.WaitForStatus(status, timeout);
    public void Refresh() => _sc.Refresh();
    public void Dispose() => _sc.Dispose();
}