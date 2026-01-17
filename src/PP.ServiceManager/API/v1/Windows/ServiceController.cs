using Microsoft.AspNetCore.Mvc;
using PP.ServiceManager.Core.Exceptions;
using PP.ServiceManager.Core.Interfaces;
using PP.ServiceManager.Core.Models;

namespace PP.ServiceManager.API.v1.Windows;

[Route("api/v1/windows/service")]
[ApiController]
public class ServiceController(IServiceManager serviceManager) : ControllerBase
{
    [HttpPost]
    [Route("restart")]
    [Consumes("application/json")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ServiceOperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IResult> RestartServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken)
    {
        try
        {
            ServiceOperationResult result = await serviceManager.RestartServiceAsync(options, cancellationToken);

            return TypedResults.Ok(result);
        }
        catch (ServiceNotFoundException ex)
        {
            return TypedResults.NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // Common for permission issues or service controller errors
            return TypedResults.InternalServerError(ex.Message);
        }
    }

    [HttpPost]
    [Route("start")]
    [Consumes("application/json")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ServiceOperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IResult> StartServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken)
    {
        try
        {
            ServiceOperationResult result = await serviceManager.StartServiceAsync(options, cancellationToken);

            return TypedResults.Ok(result);
        }
        catch (ServiceNotFoundException ex)
        {
            return TypedResults.NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // Common for permission issues or service controller errors
            return TypedResults.InternalServerError(ex.Message);
        }
    }

    [HttpPost]
    [Route("stop")]
    [Consumes("application/json")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ServiceOperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IResult> StopServiceAsync(ServiceControlOptions options, CancellationToken cancellationToken)
    {
        try
        {
            ServiceOperationResult result = await serviceManager.StopServiceAsync(options, cancellationToken);

            return TypedResults.Ok(result);
        }
        catch (ServiceNotFoundException ex)
        {
            return TypedResults.NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // Common for permission issues or service controller errors
            return TypedResults.InternalServerError(ex.Message);
        }
    }
}