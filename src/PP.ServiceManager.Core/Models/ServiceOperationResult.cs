namespace PP.ServiceManager.Core.Models;

public sealed class ServiceOperationResult
{
    public required string ServiceName { get; init; }
    public required string Action { get; init; }
    public required string Status { get; init; }
    public string? Message { get; init; }
}
