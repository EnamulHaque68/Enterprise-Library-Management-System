using LMS.BuildingBlocks.Common.Results;
using LMS.BuildingBlocks.Contracts.Catalog;

namespace LMS.BuildingBlocks.Infrastructure.Catalog;

public class LanguageService : ILanguageService
{
    private static readonly IReadOnlyCollection<LanguageDto> DefaultLanguages = new List<LanguageDto>
    {
        new() { Code = "en", Name = "English", NativeName = "English", IsActive = true },
        new() { Code = "es", Name = "Spanish", NativeName = "Español", IsActive = true },
        new() { Code = "fr", Name = "French", NativeName = "Français", IsActive = true },
        new() { Code = "de", Name = "German", NativeName = "Deutsch", IsActive = true },
        new() { Code = "zh", Name = "Chinese", NativeName = "中文", IsActive = true },
        new() { Code = "ar", Name = "Arabic", NativeName = "العربية", IsActive = true },
        new() { Code = "bn", Name = "Bengali", NativeName = "বাংলা", IsActive = true },
        new() { Code = "hi", Name = "Hindi", NativeName = "हिन्दी", IsActive = true },
        new() { Code = "ja", Name = "Japanese", NativeName = "日本語", IsActive = true },
        new() { Code = "ru", Name = "Russian", NativeName = "Русский", IsActive = true },
        new() { Code = "pt", Name = "Portuguese", NativeName = "Português", IsActive = true },
        new() { Code = "it", Name = "Italian", NativeName = "Italiano", IsActive = true },
        new() { Code = "ko", Name = "Korean", NativeName = "한국어", IsActive = true },
        new() { Code = "ur", Name = "Urdu", NativeName = "اردو", IsActive = true },
        new() { Code = "tr", Name = "Turkish", NativeName = "Türkçe", IsActive = true }
    }.AsReadOnly();

    public Task<Result<IReadOnlyCollection<LanguageDto>>> GetLanguagesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Result<IReadOnlyCollection<LanguageDto>>.Success(DefaultLanguages));
    }
}
