using BookCatalog.Functions;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions.Tests;

public class BookMutationsTests
{
    [Fact]
    public async Task CreateAsync_GeneratesIdentityAndCreationDateAndPersistsFields()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = new Book
        {
            Id = 12345,
            Title = "A title",
            Author = "An author",
            ISBN = "1234567890123",
            PublishedYear = 1999,
            IsActive = true,
            CreatedDate = new DateTime(2001, 1, 1)
        };
        var before = DateTime.Now;

        var created = await new BookMutations(database.Db).CreateAsync(book);
        var after = DateTime.Now;

        Assert.True(created.Id > 0);
        Assert.NotEqual(12345, created.Id);
        Assert.InRange(created.CreatedDate, before, after);
        var stored = await database.Db.Books.AsNoTracking().SingleAsync();
        Assert.Equal(created.Id, stored.Id);
        Assert.Equal(created.CreatedDate, stored.CreatedDate);
        Assert.Equal("A title", stored.Title);
        Assert.Equal("An author", stored.Author);
        Assert.Equal("1234567890123", stored.ISBN);
        Assert.Equal(1999, stored.PublishedYear);
        Assert.True(stored.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_ChangesEditableFieldsButPreservesIdentityAndCreationDate()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var originalDate = new DateTime(2001, 2, 3, 4, 5, 6);
        var book = new Book
        {
            Title = "Old title",
            Author = "Old author",
            ISBN = "123",
            PublishedYear = 1980,
            IsActive = true,
            CreatedDate = originalDate
        };
        database.Db.Books.Add(book);
        await database.Db.SaveChangesAsync();
        var id = book.Id;
        database.Db.ChangeTracker.Clear();
        var changes = new Book
        {
            Id = id + 100,
            Title = "New title",
            Author = "New author",
            ISBN = null,
            PublishedYear = null,
            IsActive = false,
            CreatedDate = new DateTime(2020, 1, 1)
        };

        var updated = await new BookMutations(database.Db).UpdateAsync(id, changes);

        Assert.NotNull(updated);
        Assert.Equal(id, updated.Id);
        var stored = await database.Db.Books.AsNoTracking().SingleAsync();
        Assert.Equal(id, stored.Id);
        Assert.Equal(originalDate, stored.CreatedDate);
        Assert.Equal("New title", stored.Title);
        Assert.Equal("New author", stored.Author);
        Assert.Null(stored.ISBN);
        Assert.Null(stored.PublishedYear);
        Assert.False(stored.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_MissingRow_ReturnsNullWithoutChangingExistingRows()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.Add(new Book { Title = "Existing", Author = "Author" });
        await database.Db.SaveChangesAsync();
        database.Db.ChangeTracker.Clear();

        var updated = await new BookMutations(database.Db).UpdateAsync(
            int.MaxValue, new Book { Title = "Changed", Author = "Changed" });

        Assert.Null(updated);
        Assert.Equal("Existing", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);
    }

    [Fact]
    public async Task DeleteAsync_DeletesOnlyTheRequestedRowAndReturnsFalseWhenMissing()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var deleted = new Book { Title = "Delete", Author = "Author" };
        database.Db.Books.AddRange(deleted, new Book { Title = "Keep", Author = "Author" });
        await database.Db.SaveChangesAsync();
        var id = deleted.Id;
        database.Db.ChangeTracker.Clear();
        var mutations = new BookMutations(database.Db);

        Assert.True(await mutations.DeleteAsync(id));
        Assert.False(await mutations.DeleteAsync(id));
        Assert.False(await mutations.DeleteAsync(int.MaxValue));
        Assert.Equal("Keep", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);
    }

    [Theory]
    [InlineData(nameof(Book.Title), 200, false)]
    [InlineData(nameof(Book.Author), 100, false)]
    [InlineData(nameof(Book.ISBN), 13, true)]
    public async Task Model_MapsStringConstraints(string propertyName, int maxLength, bool nullable)
    {
        await using var database = new SqlTestDatabase();
        var options = new DbContextOptionsBuilder<BookCatalogDbContext>()
            .UseSqlServer(database.ConnectionString)
            .EnableServiceProviderCaching(false)
            .Options;
        await using var db = new BookCatalogDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var property = db.Model.FindEntityType(typeof(Book))!.FindProperty(propertyName)!;

        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(nullable, property.IsNullable);
    }
}
