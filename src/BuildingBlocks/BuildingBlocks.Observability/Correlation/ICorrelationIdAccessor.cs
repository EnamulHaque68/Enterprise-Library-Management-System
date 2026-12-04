namespace LMS.BuildingBlocks.Observability.Correlation;

public interface ICorrelationIdAccessor
{
    string CorrelationId { get; }
    void SetCorrelationId(string correlationId);
}
