using BookCatalog.Functions;

namespace BookCatalog.Functions.Tests;

public class BookQueriesTests
{
    [Fact]
    public async Task ListAsync_ExcludesInactiveBooks()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.AddRange(
            new Book { Title = "Visible", Author = "Author", IsActive = true },
            new Book { Title = "Hidden", Author = "Author", IsActive = false });
        await database.Db.SaveChangesAsync();

        var books = await new BookQueries(database.Db).ListAsync();

        Assert.Equal(new[] { "Visible" }, books.Select(book => book.Title));
    }

    [Fact]
    public async Task ListAsync_NoActiveBooks_ReturnsEmpty()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.Add(new Book { Title = "Hidden", Author = "Author", IsActive = false });
        await database.Db.SaveChangesAsync();

        var books = await new BookQueries(database.Db).ListAsync();

        Assert.Empty(books);
    }

    [Fact]
    public async Task ListAsync_OrdersBySqlCollationThenId()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.AddRange(
            new Book { Title = "alpha", Author = "First", IsActive = true },
            new Book { Title = "Alpha", Author = "Second", IsActive = true },
            new Book { Title = "Éclair", Author = "Fourth", IsActive = true },
            new Book { Title = "Eclair", Author = "Third", IsActive = true });
        await database.Db.SaveChangesAsync();

        var books = await new BookQueries(database.Db).ListAsync();

        Assert.Equal(new[] { "First", "Second", "Third", "Fourth" }, books.Select(book => book.Author));
    }

    [Fact]
    public async Task FindAsync_IncludesInactiveAndReturnsNullForMissing()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var hidden = new Book { Title = "Hidden", Author = "Author", IsActive = false };
        database.Db.Books.Add(hidden);
        await database.Db.SaveChangesAsync();
        var queries = new BookQueries(database.Db);

        var found = await queries.FindAsync(hidden.Id);
        Assert.Equal(hidden.Id, found?.Id);
        Assert.False(found?.IsActive);
        Assert.Null(await queries.FindAsync(int.MaxValue));
    }
}
