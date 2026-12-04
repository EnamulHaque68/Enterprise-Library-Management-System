using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Reports;

public interface IReportService
{
    Task<Result<List<ReportDefinitionDto>>> GetReportCatalogueAsync(CancellationToken ct = default);
    Task<Result<ReportResultDto>> GenerateReportAsync(ReportFilterRequest request, CancellationToken ct = default);
    Task<Result<ExportReportResultDto>> ExportReportToCsvAsync(ReportFilterRequest request, CancellationToken ct = default);
}
