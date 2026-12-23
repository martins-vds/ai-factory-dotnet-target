using BookCatalog.Functions;
using BookCatalog.SpecReset;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions.Tests;

public class ResetRunnerTests
{
    [Fact]
    public async Task Reset_DefaultState_LoadsExactFixture()
    {
        await using var database = new SqlTestDatabase();
        await ResetRunner.RunAsync(database.ConnectionString, "default");

        var books = await database.Db.Books.OrderBy(book => book.Id).ToListAsync();

        Assert.Collection(books,
            book => AssertBook(book, 101, "alpha", "Ada Alpha", "9780000000101", 2001, true, new DateTime(2020, 1, 2, 3, 4, 5)),
            book => AssertBook(book, 102, "Alpha", "Alan Beta", null, null, true, new DateTime(2021, 2, 3, 4, 5, 6)),
            book => AssertBook(book, 103, "Beta", "B. Reader", "9780000000103", 2003, true, new DateTime(2022, 3, 4, 5, 6, 7)),
            book => AssertBook(book, 104, "Eclair", "C. Reader", "9780000000104", 2004, true, new DateTime(2023, 4, 5, 6, 7, 8)),
            book => AssertBook(book, 105, "Éclair", "D. Reader", "9780000000105", 2005, true, new DateTime(2024, 5, 6, 7, 8, 9)),
            book => AssertBook(book, 106, "Hidden book", "H. Reader", null, null, false, new DateTime(2025, 6, 7, 8, 9, 10)));
    }

    [Fact]
    public async Task Reset_UnknownState_LeavesDatabaseUntouched()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.Add(new Book { Title = "Keep", Author = "Author" });
        await database.Db.SaveChangesAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => ResetRunner.RunAsync(database.ConnectionString, "unknown"));
        Assert.Equal("Keep", (await database.Db.Books.SingleAsync()).Title);
    }

    private static void AssertBook(Book book, int id, string title, string author, string? isbn, int? year, bool active, DateTime created)
    {
        Assert.Equal((id, title, author, isbn, year, active, created),
            (book.Id, book.Title, book.Author, book.ISBN, book.PublishedYear, book.IsActive, book.CreatedDate));
    }
}
