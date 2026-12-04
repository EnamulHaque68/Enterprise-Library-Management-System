namespace LMS.BuildingBlocks.Domain.Entities.Catalog;

public class BookAuthor : IEntity
{
    public Guid BookId { get; set; }
    public Guid AuthorId { get; set; }
    public int OrderIndex { get; set; } = 1;
    public string Role { get; set; } = "Primary"; // Primary, Co-Author, Editor, Translator, Illustrator

    public Book Book { get; set; } = null!;
    public Author Author { get; set; } = null!;

    public object? GetId() => (BookId, AuthorId);
}
