namespace LMS.BuildingBlocks.Contracts.System;

public sealed record SystemStatusDto
{
    public required string Status { get; init; }
    public required bool DatabaseConnected { get; init; }
    public required int TenantCount { get; init; }
    public required DateTime TimestampUtc { get; init; }
}
