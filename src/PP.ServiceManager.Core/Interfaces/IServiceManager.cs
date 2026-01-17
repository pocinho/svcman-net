using PP.ServiceManager.Core.Models;

namespace PP.ServiceManager.Core.Interfaces;

public interface IServiceManager
{
    /// <summary>
    /// Starts a Windows service.
    /// </summary>
    /// <param name="options">Options for controlling the service.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A result indicating the outcome of the operation.</returns>
    Task<ServiceOperationResult> StartServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken);

    /// <summary>
    /// Stops a Windows service.
    /// </summary>
    /// <param name="options">Options for controlling the service.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A result indicating the outcome of the operation.</returns>
    Task<ServiceOperationResult> StopServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken);

    /// <summary>
    /// Restarts a Windows service.
    /// </summary>
    /// <param name="options">Options for controlling the service.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A result indicating the outcome of the operation.</returns>
    Task<ServiceOperationResult> RestartServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken);
}