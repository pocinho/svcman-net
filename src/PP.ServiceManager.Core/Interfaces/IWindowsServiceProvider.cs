namespace PP.ServiceManager.Core.Interfaces;

public interface IWindowsServiceProvider
{
    /// <summary>
    /// Return the names of all services that are registered on this machine.
    /// </summary>
    IEnumerable<string> GetServiceNames();
}