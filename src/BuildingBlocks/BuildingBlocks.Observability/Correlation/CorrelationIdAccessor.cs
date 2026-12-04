namespace LMS.BuildingBlocks.Observability.Correlation;

public class CorrelationIdAccessor : ICorrelationIdAccessor
{
    private static readonly AsyncLocal<string?> _currentCorrelationId = new();

    public string CorrelationId
    {
        get => _currentCorrelationId.Value ?? Guid.NewGuid().ToString("N");
        private set => _currentCorrelationId.Value = value;
    }

    public void SetCorrelationId(string correlationId)
    {
        CorrelationId = correlationId;
    }
}
