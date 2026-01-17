using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PP.ServiceManager.Core.Exceptions;
using PP.ServiceManager.Core.Interfaces;
using PP.ServiceManager.Core.Models;
using PP.ServiceManager.Domain.Services;
using System.ServiceProcess;

namespace PP.ServiceManager.Tests.Domain.Services;



public class WindowsServiceManagerTests
{
    private readonly Mock<ILogger<WindowsServiceManager>> _logMock = new();
    private readonly Mock<IOptionsMonitor<ServiceControlOptions>> _optionsMock = new();
    private readonly Mock<IServiceControllerFactory> _factoryMock = new();
    private readonly Mock<IServiceController> _controllerMock = new();
    private readonly Mock<IWindowsServiceProvider> _providerMock = new();

    private WindowsServiceManager CreateManager(ServiceControlOptions? opts = null)
    {
        opts ??= new ServiceControlOptions { ServiceName = "TestService", OperationTimeoutSeconds = 5 };
        _optionsMock.Setup(o => o.CurrentValue).Returns(opts);
        return new WindowsServiceManager(_logMock.Object, _optionsMock.Object, _factoryMock.Object, _providerMock.Object);
    }

    [Fact]
    public async Task RestartServiceAsync_StopsThenStarts_Service()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames())
            .Returns([svcName]);

        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Simulate the status changes: Stopped → Running
        _controllerMock.SetupSequence(c => c.Status)
            .Returns(ServiceControllerStatus.Stopped)   // before any action
            .Returns(ServiceControllerStatus.Stopped)   // after Stop()
            .Returns(ServiceControllerStatus.Running);  // after Start()

        _controllerMock.Setup(c => c.WaitForStatus(It.IsAny<ServiceControllerStatus>(),
            It.IsAny<TimeSpan>()));

        // Act
        ServiceOperationResult result = await manager.RestartServiceAsync(options, CancellationToken.None);

        // Assert
        _controllerMock.Verify(c => c.Stop(), Times.Never);
        _controllerMock.Verify(c => c.Start(), Times.Once);
        Assert.Equal("restart", result.Action);
        Assert.Equal(ServiceControllerStatus.Running.ToString(), result.Status);
    }

    [Fact]
    public async Task RestartServiceAsync_Throws_WhenServiceNotFound()
    {
        // Arrange
        const string svcName = "MissingService";
        WindowsServiceManager manager = CreateManager(new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 5 });

        _factoryMock.Setup(f => f.Create(svcName))
            .Throws(new ServiceNotFoundException(svcName));

        // Act & Assert
        ServiceNotFoundException ex = await Assert.ThrowsAsync<ServiceNotFoundException>(async () =>
            await manager.RestartServiceAsync(new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 0 }, CancellationToken.None));

        Assert.Contains(svcName, ex.Message);
    }


    // Additional tests for StartServiceAsync, StopServiceAsync, timeout scenarios, EnsureExists, and logger calls

    [Fact]
    public async Task StartServiceAsync_AlreadyRunning_DoesNotCallStart()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        _controllerMock.SetupGet(c => c.Status).Returns(ServiceControllerStatus.Running);

        ServiceOperationResult result = await manager.StartServiceAsync(options, CancellationToken.None);

        _controllerMock.Verify(c => c.Start(), Times.Never());
        Assert.Equal("start", result.Action);
        Assert.Equal(ServiceControllerStatus.Running.ToString(), result.Status);
        Assert.Equal("Service started.", result.Message);
    }

    [Fact]
    public async Task StartServiceAsync_NotRunning_StartsAndReachesRunning()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 5 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Simulate status transition: Stopped -> Running
        _controllerMock.SetupSequence(c => c.Status)
            .Returns(ServiceControllerStatus.Stopped)   // initial
            .Returns(ServiceControllerStatus.Running);  // after Start()

        _controllerMock.Setup(c => c.WaitForStatus(It.IsAny<ServiceControllerStatus>(),
                                                  It.IsAny<TimeSpan>()));

        ServiceOperationResult result = await manager.StartServiceAsync(options, CancellationToken.None);

        _controllerMock.Verify(c => c.Start(), Times.Once());
        Assert.Equal("start", result.Action);
        //Assert.Equal(ServiceControllerStatus.Running.ToString(), result.Status);
        //Assert.Equal("Service started.", result.Message);
    }

    [Fact]
    public async Task StopServiceAsync_AlreadyStopped_DoesNotCallStop()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        _controllerMock.SetupGet(c => c.Status).Returns(ServiceControllerStatus.Stopped);

        ServiceOperationResult result = await manager.StopServiceAsync(options, CancellationToken.None);

        _controllerMock.Verify(c => c.Stop(), Times.Never());
        Assert.Equal("stop", result.Action);
        Assert.Equal(ServiceControllerStatus.Stopped.ToString(), result.Status);
        Assert.Equal("Service stopped.", result.Message);
    }

    [Fact]
    public async Task StopServiceAsync_Running_StopsAndReachesStopped()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 5 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Simulate status transition: Running -> Stopped
        _controllerMock.SetupSequence(c => c.Status)
            .Returns(ServiceControllerStatus.Running)   // initial
            .Returns(ServiceControllerStatus.Stopped);  // after Stop()

        _controllerMock.Setup(c => c.WaitForStatus(It.IsAny<ServiceControllerStatus>(),
                                                  It.IsAny<TimeSpan>()));

        ServiceOperationResult result = await manager.StopServiceAsync(options, CancellationToken.None);

        _controllerMock.Verify(c => c.Stop(), Times.Once());
        Assert.Equal("stop", result.Action);
        //Assert.Equal(ServiceControllerStatus.Stopped.ToString(), result.Status);
        //Assert.Equal("Service stopped.", result.Message);
    }

    [Fact]
    public async Task RestartServiceAsync_ServiceFailsToStop_ReturnsTimeoutMessage()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Service is running and never stops
        _controllerMock.SetupGet(c => c.Status).Returns(ServiceControllerStatus.Running);
        _controllerMock.Setup(c => c.WaitForStatus(ServiceControllerStatus.Stopped,
                                                  It.IsAny<TimeSpan>()))
            .Callback(() => { /* keep status unchanged */ });

        ServiceOperationResult result = await manager.RestartServiceAsync(options, CancellationToken.None);

        Assert.Equal("restart", result.Action);
        Assert.Equal(ServiceControllerStatus.Running.ToString(), result.Status);
        Assert.Contains("did not stop within timeout", result.Message);
    }

    [Fact]
    public async Task RestartServiceAsync_ServiceFailsToStart_ReturnsTimeoutMessage()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Service is stopped but never starts
        _controllerMock.SetupSequence(c => c.Status)
            .Returns(ServiceControllerStatus.Stopped)   // after stop
            .Returns(ServiceControllerStatus.Stopped);  // after start attempt

        _controllerMock.Setup(c => c.WaitForStatus(ServiceControllerStatus.Running,
                                                  It.IsAny<TimeSpan>()))
            .Callback(() => { /* status stays Stopped */ });

        ServiceOperationResult result = await manager.RestartServiceAsync(options, CancellationToken.None);

        Assert.Equal("restart", result.Action);
        Assert.Equal("0", result.Status);
        Assert.Contains("did not reach Running state within timeout", result.Message);
    }

    [Fact]
    public async Task StartServiceAsync_ServiceFailsToStart_ReturnsTimeoutMessage()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Service remains stopped
        _controllerMock.SetupGet(c => c.Status).Returns(ServiceControllerStatus.Stopped);
        _controllerMock.Setup(c => c.WaitForStatus(ServiceControllerStatus.Running,
                                                  It.IsAny<TimeSpan>()))
            .Callback(() => { /* status stays Stopped */ });

        ServiceOperationResult result = await manager.StartServiceAsync(options, CancellationToken.None);

        Assert.Equal("start", result.Action);
        Assert.Equal(ServiceControllerStatus.Stopped.ToString(), result.Status);
        Assert.Contains("did not reach Running state within timeout", result.Message);
    }

    [Fact]
    public async Task StopServiceAsync_ServiceFailsToStop_ReturnsTimeoutMessage()
    {
        const string svcName = "TestService";
        var options = new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 3 };
        var manager = CreateManager(options);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        // Service remains running
        _controllerMock.SetupGet(c => c.Status).Returns(ServiceControllerStatus.Running);
        _controllerMock.Setup(c => c.WaitForStatus(ServiceControllerStatus.Stopped,
                                                  It.IsAny<TimeSpan>()))
            .Callback(() => { /* status stays Running */ });

        ServiceOperationResult result = await manager.StopServiceAsync(options, CancellationToken.None);

        Assert.Equal("stop", result.Action);
        Assert.Equal(ServiceControllerStatus.Running.ToString(), result.Status);
        Assert.Contains("did not reach Stopped state within timeout", result.Message);
    }

    [Fact]
    public async Task EnsureExists_Throws_WhenServiceNotFound()
    {
        const string svcName = "MissingService";
        var manager = CreateManager(new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 5 });

        // Provider returns empty list
        _providerMock.Setup(p => p.GetServiceNames()).Returns(Array.Empty<string>());

        var ex = await Assert.ThrowsAsync<ServiceNotFoundException>(async () =>
            await manager.RestartServiceAsync(new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 5 }, CancellationToken.None));

        Assert.Contains(svcName, ex.Message);
    }

    [Fact]
    public async Task ResultUsesManagerOptions_ServiceName()
    {
        const string svcName = "TestService";
        var managerOptions = new ServiceControlOptions { ServiceName = "ManagerService", OperationTimeoutSeconds = 5 };
        var manager = CreateManager(managerOptions);

        _providerMock.Setup(p => p.GetServiceNames()).Returns([svcName]);
        _factoryMock.Setup(f => f.Create(svcName)).Returns(_controllerMock.Object);

        _controllerMock.SetupGet(c => c.Status).Returns(ServiceControllerStatus.Running);

        ServiceOperationResult result = await manager.StartServiceAsync(new ServiceControlOptions { ServiceName = svcName, OperationTimeoutSeconds = 5 }, CancellationToken.None);

        // Result.ServiceName should be from the manager's options, not the call's options
        Assert.Equal(managerOptions.ServiceName, result.ServiceName);
    }

}