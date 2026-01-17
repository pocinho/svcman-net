using System.ServiceProcess;

namespace PP.ServiceManager.Core.Interfaces;

public interface IServiceController : IDisposable
{
    ServiceControllerStatus Status { get; }
    void Start();
    void Stop();
    void WaitForStatus(ServiceControllerStatus status, TimeSpan timeout);
    void Refresh();
}