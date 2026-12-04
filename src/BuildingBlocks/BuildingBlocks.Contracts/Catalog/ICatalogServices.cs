using LMS.BuildingBlocks.Common.Pagination;
using LMS.BuildingBlocks.Common.Results;

namespace LMS.BuildingBlocks.Contracts.Catalog;

public interface IBookService
{
    Task<Result<PagedList<BookDto>>> GetBooksAsync(BookFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<BookDto>> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BookDto>> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken = default);
    Task<Result<BookDto>> UpdateBookAsync(Guid id, UpdateBookRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> ArchiveBookAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<bool>> RestoreBookAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteBookAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IAuthorService
{
    Task<Result<PagedList<AuthorDto>>> GetAuthorsAsync(AuthorFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<AuthorDto>> GetAuthorByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<AuthorDto>> CreateAuthorAsync(CreateAuthorRequest request, CancellationToken cancellationToken = default);
    Task<Result<AuthorDto>> UpdateAuthorAsync(Guid id, UpdateAuthorRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAuthorAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IPublisherService
{
    Task<Result<PagedList<PublisherDto>>> GetPublishersAsync(PublisherFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<PublisherDto>> GetPublisherByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<PublisherDto>> CreatePublisherAsync(CreatePublisherRequest request, CancellationToken cancellationToken = default);
    Task<Result<PublisherDto>> UpdatePublisherAsync(Guid id, UpdatePublisherRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeletePublisherAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ICategoryService
{
    Task<Result<PagedList<CategoryDto>>> GetCategoriesAsync(CategoryFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<CategoryDto>> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<CategoryDto>> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCategoryAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IClassificationService
{
    Task<Result<PagedList<ClassificationDto>>> GetClassificationsAsync(ClassificationFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<ClassificationDto>> GetClassificationByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ClassificationDto>> CreateClassificationAsync(CreateClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<ClassificationDto>> UpdateClassificationAsync(Guid id, UpdateClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteClassificationAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ISubjectService
{
    Task<Result<PagedList<SubjectDto>>> GetSubjectsAsync(SubjectFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<SubjectDto>> GetSubjectByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SubjectDto>> CreateSubjectAsync(CreateSubjectRequest request, CancellationToken cancellationToken = default);
    Task<Result<SubjectDto>> UpdateSubjectAsync(Guid id, UpdateSubjectRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteSubjectAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ILanguageService
{
    Task<Result<IReadOnlyCollection<LanguageDto>>> GetLanguagesAsync(CancellationToken cancellationToken = default);
}
