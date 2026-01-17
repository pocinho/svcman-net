using PP.ServiceManager.Core.Interfaces;
using System.ServiceProcess;

namespace PP.ServiceManager.Domain.Services;

public sealed class WindowsServiceProvider : IWindowsServiceProvider
{
    public IEnumerable<string> GetServiceNames()
    {
        return ServiceController.GetServices().Select(s => s.ServiceName);
    }
}