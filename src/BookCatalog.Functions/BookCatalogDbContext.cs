using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions;

public sealed class BookCatalogDbContext(DbContextOptions<BookCatalogDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.Property(entity => entity.Title).HasMaxLength(200);
            book.Property(entity => entity.Author).HasMaxLength(100);
            book.Property(entity => entity.ISBN).HasMaxLength(13);
        });
    }
}
