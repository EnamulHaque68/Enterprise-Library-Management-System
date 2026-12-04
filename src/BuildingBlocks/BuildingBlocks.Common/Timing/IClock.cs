namespace LMS.BuildingBlocks.Common.Timing;

public interface IClock
{
    DateTime UtcNow { get; }
}
