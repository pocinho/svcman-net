using PP.ServiceManager.Core.Interfaces;

namespace PP.ServiceManager.Domain.Services;

public sealed class ServiceControllerFactory : IServiceControllerFactory
{
    public IServiceController Create(string serviceName) =>
        new RealServiceController(serviceName);
}
