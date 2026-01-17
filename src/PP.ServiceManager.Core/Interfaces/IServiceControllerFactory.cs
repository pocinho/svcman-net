namespace PP.ServiceManager.Core.Interfaces;

public interface IServiceControllerFactory
{
    IServiceController Create(string serviceName);
}