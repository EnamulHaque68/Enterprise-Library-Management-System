using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Settings;

public interface ISettingsService
{
    Task<Result<IReadOnlyList<SystemSettingDto>>> GetAllSettingsAsync(string? scope = null, Guid? scopeId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SystemSettingDto>>> GetSettingsByCategoryAsync(string category, string? scope = null, Guid? scopeId = null, CancellationToken ct = default);
    Task<Result<bool>> UpdateSettingsAsync(BatchUpdateSettingsRequest request, string? scope = null, Guid? scopeId = null, CancellationToken ct = default);
    Task<Result<EffectiveSettingsDto>> GetEffectiveSettingsAsync(Guid? branchId = null, CancellationToken ct = default);
    Task<Result<bool>> ResetCategoryToDefaultsAsync(string category, string? scope = null, Guid? scopeId = null, CancellationToken ct = default);
}
