namespace BookCatalog.Functions;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string? ISBN { get; set; }
    public int? PublishedYear { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}
