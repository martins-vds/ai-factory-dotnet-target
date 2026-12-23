using BookCatalog.Functions;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.SpecReset;

public static class ResetRunner
{
    public static async Task RunAsync(string connectionString, string state)
    {
        if (state != "default")
        {
            throw new ArgumentException("Only the default reset state is supported.", nameof(state));
        }

        ResetSafety.ValidateConnection(connectionString);
        var options = new DbContextOptionsBuilder<BookCatalogDbContext>().UseSqlServer(connectionString).Options;
        await using var db = new BookCatalogDbContext(options);
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        await db.Database.OpenConnectionAsync();
        try
        {
            await db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Books] ON");
            db.Books.AddRange(
                new Book { Id = 101, Title = "alpha", Author = "Ada Alpha", ISBN = "9780000000101", PublishedYear = 2001, IsActive = true, CreatedDate = new DateTime(2020, 1, 2, 3, 4, 5) },
                new Book { Id = 102, Title = "Alpha", Author = "Alan Beta", IsActive = true, CreatedDate = new DateTime(2021, 2, 3, 4, 5, 6) },
                new Book { Id = 103, Title = "Beta", Author = "B. Reader", ISBN = "9780000000103", PublishedYear = 2003, IsActive = true, CreatedDate = new DateTime(2022, 3, 4, 5, 6, 7) },
                new Book { Id = 104, Title = "Eclair", Author = "C. Reader", ISBN = "9780000000104", PublishedYear = 2004, IsActive = true, CreatedDate = new DateTime(2023, 4, 5, 6, 7, 8) },
                new Book { Id = 105, Title = "Éclair", Author = "D. Reader", ISBN = "9780000000105", PublishedYear = 2005, IsActive = true, CreatedDate = new DateTime(2024, 5, 6, 7, 8, 9) },
                new Book { Id = 106, Title = "Hidden book", Author = "H. Reader", IsActive = false, CreatedDate = new DateTime(2025, 6, 7, 8, 9, 10) });
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Books] OFF");
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }
}
