using BookCatalog.Functions;
using BookCatalog.SpecReset;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions.Tests;

public class BookQueriesTests
{
    [Fact]
    public async Task ListAsync_ExcludesInactiveBooks()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog")
            ?? throw new InvalidOperationException("ConnectionStrings__BookCatalog is required.");
        ResetSafety.ValidateConnection(connectionString);
        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = $"BookCatalog{Guid.NewGuid():N}Spec"
        };
        var options = new DbContextOptionsBuilder<BookCatalogDbContext>().UseSqlServer(builder.ConnectionString).Options;
        await using var db = new BookCatalogDbContext(options);
        try
        {
            await db.Database.EnsureCreatedAsync();
            db.Books.AddRange(
                new Book { Title = "Visible", Author = "Author", IsActive = true },
                new Book { Title = "Hidden", Author = "Author", IsActive = false });
            await db.SaveChangesAsync();

            var books = await new BookQueries(db).ListAsync();

            Assert.Equal(new[] { "Visible" }, books.Select(book => book.Title));
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
