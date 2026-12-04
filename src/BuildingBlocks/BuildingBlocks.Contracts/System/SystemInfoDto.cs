namespace LMS.BuildingBlocks.Contracts.System;

public sealed record SystemInfoDto
{
    public required string Environment { get; init; }
    public required string Version { get; init; }
    public required string RuntimeFramework { get; init; }
    public required string MachineName { get; init; }
    public required DateTime TimestampUtc { get; init; }
}
