using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions;

public sealed class BookCatalogDbContext(DbContextOptions<BookCatalogDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}
