using System.ComponentModel.DataAnnotations;

namespace BookCatalog.Functions;

public sealed class Book
{
    public int Id { get; set; }
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = null!;
    [Required]
    [StringLength(100)]
    public string Author { get; set; } = null!;
    [StringLength(13)]
    public string? ISBN { get; set; }
    [Display(Name = "Published Year")]
    [Range(1800, 2100)]
    public int? PublishedYear { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}
