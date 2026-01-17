namespace PP.ServiceManager.Core.Exceptions;

public sealed class ServiceNotFoundException(string serviceName) : Exception($"Windows Service '{serviceName}' was not found.")
{
}