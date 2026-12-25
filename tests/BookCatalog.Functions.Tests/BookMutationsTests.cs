using BookCatalog.Functions;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions.Tests;

public class BookMutationsTests
{
    public static IEnumerable<object[]> InvalidBooks()
    {
        yield return [new Book { Title = null!, Author = "Author" }, "title", "The Title field is required."];
        yield return [new Book { Title = "", Author = "Author" }, "title", "The Title field is required."];
        yield return [new Book { Title = "   ", Author = "Author" }, "title", "The Title field is required."];
        yield return [new Book { Title = new string('x', 201), Author = "Author" }, "title", "The field Title must be a string with a maximum length of 200."];
        yield return [new Book { Title = "Title", Author = null! }, "author", "The Author field is required."];
        yield return [new Book { Title = "Title", Author = "" }, "author", "The Author field is required."];
        yield return [new Book { Title = "Title", Author = "   " }, "author", "The Author field is required."];
        yield return [new Book { Title = "Title", Author = new string('x', 101) }, "author", "The field Author must be a string with a maximum length of 100."];
        yield return [new Book { Title = "Title", Author = "Author", ISBN = new string('x', 14) }, "isbn", "The field ISBN must be a string with a maximum length of 13."];
        yield return [new Book { Title = "Title", Author = "Author", PublishedYear = 1799 }, "publishedYear", "The field Published Year must be between 1800 and 2100."];
        yield return [new Book { Title = "Title", Author = "Author", PublishedYear = 2101 }, "publishedYear", "The field Published Year must be between 1800 and 2100."];
    }

    [Theory]
    [MemberData(nameof(InvalidBooks))]
    public async Task CreateAsync_InvalidFieldsRefusedWithoutPersisting(Book book, string field, string message)
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var originalId = book.Id = 123;
        var originalDate = book.CreatedDate = new DateTime(2001, 1, 1);

        var error = await Assert.ThrowsAsync<BookValidationException>(
            () => new BookMutations(database.Db).CreateAsync(book));

        Assert.Equal([message], Assert.Single(error.Errors).Value);
        Assert.True(error.Errors.ContainsKey(field));
        Assert.Equal(originalId, book.Id);
        Assert.Equal(originalDate, book.CreatedDate);
        Assert.Empty(database.Db.ChangeTracker.Entries<Book>());
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

    [Theory]
    [MemberData(nameof(InvalidBooks))]
    public async Task UpdateAsync_InvalidFieldsRefusedWithoutPersisting(Book changes, string field, string message)
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var original = new Book
        {
            Title = "Original",
            Author = "Writer",
            ISBN = "x",
            PublishedYear = 1980,
            IsActive = true,
            CreatedDate = new DateTime(2001, 1, 1)
        };
        database.Db.Books.Add(original);
        await database.Db.SaveChangesAsync();
        var id = original.Id;
        database.Db.ChangeTracker.Clear();

        var error = await Assert.ThrowsAsync<BookValidationException>(
            () => new BookMutations(database.Db).UpdateAsync(id, changes));

        Assert.Equal([message], Assert.Single(error.Errors).Value);
        Assert.True(error.Errors.ContainsKey(field));
        await database.Db.SaveChangesAsync();
        var stored = await database.Db.Books.AsNoTracking().SingleAsync();
        Assert.Equal(id, stored.Id);
        Assert.Equal("Original", stored.Title);
        Assert.Equal("Writer", stored.Author);
        Assert.Equal("x", stored.ISBN);
        Assert.Equal(1980, stored.PublishedYear);
        Assert.True(stored.IsActive);
        Assert.Equal(new DateTime(2001, 1, 1), stored.CreatedDate);
    }

    [Theory]
    [InlineData(1800, "not-an-isbn!")]
    [InlineData(2100, "1234567890123")]
    public async Task CreateAndUpdateAsync_ValidBoundariesPersistUnchanged(int year, string isbn)
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = new Book
        {
            Title = " " + new string('t', 198) + " ",
            Author = " " + new string('a', 98) + " ",
            ISBN = isbn,
            PublishedYear = year
        };
        var mutations = new BookMutations(database.Db);

        var created = await mutations.CreateAsync(book);
        database.Db.ChangeTracker.Clear();
        var updated = await mutations.UpdateAsync(created.Id, book);

        Assert.NotNull(updated);
        var stored = await database.Db.Books.AsNoTracking().SingleAsync();
        Assert.Equal(book.Title, stored.Title);
        Assert.Equal(book.Author, stored.Author);
        Assert.Equal(isbn, stored.ISBN);
        Assert.Equal(year, stored.PublishedYear);
    }

    [Fact]
    public async Task UpdateAsync_InvalidMissingRow_ValidatesBeforeLookup()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();

        var error = await Assert.ThrowsAsync<BookValidationException>(
            () => new BookMutations(database.Db).UpdateAsync(int.MaxValue, new Book { Author = "Writer" }));

        Assert.Equal(["The Title field is required."], error.Errors["title"]);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task CreateAsync_RefusesMissingTitleWithoutPersisting()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = new Book { Author = "Author" };

        var error = await Assert.ThrowsAsync<BookValidationException>(
            () => new BookMutations(database.Db).CreateAsync(book));

        Assert.Equal(["The Title field is required."], error.Errors["title"]);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task CreateAsync_ReturnsErrorsForAllInvalidFields()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = new Book { ISBN = "12345678901234", PublishedYear = 1799 };

        var error = await Assert.ThrowsAsync<BookValidationException>(
            () => new BookMutations(database.Db).CreateAsync(book));

        Assert.Equal(["The Title field is required."], error.Errors["title"]);
        Assert.Equal(["The Author field is required."], error.Errors["author"]);
        Assert.Equal(["The field ISBN must be a string with a maximum length of 13."], error.Errors["isbn"]);
        Assert.Equal(["The field Published Year must be between 1800 and 2100."], error.Errors["publishedYear"]);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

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
