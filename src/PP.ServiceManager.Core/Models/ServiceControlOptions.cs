namespace PP.ServiceManager.Core.Models;

public sealed class ServiceControlOptions
{
    public required string ServiceName { get; set; }
    public required ushort OperationTimeoutSeconds { get; set; }
}