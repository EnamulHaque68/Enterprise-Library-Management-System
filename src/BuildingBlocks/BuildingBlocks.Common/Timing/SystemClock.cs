namespace LMS.BuildingBlocks.Common.Timing;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
