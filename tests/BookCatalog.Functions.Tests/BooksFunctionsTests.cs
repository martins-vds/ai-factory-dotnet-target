using System.Reflection;
using BookCatalog.Functions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace BookCatalog.Functions.Tests;

public class BooksFunctionsTests
{
    [Theory]
    [InlineData(nameof(BooksFunctions.ListBooks), "books")]
    [InlineData(nameof(BooksFunctions.GetBook), "books/{id:int}")]
    public void ReadFunctions_RequireFunctionAuthorization(string method, string route)
    {
        var trigger = typeof(BooksFunctions).GetMethod(method)!.GetParameters()
            .Select(parameter => parameter.GetCustomAttribute<HttpTriggerAttribute>())
            .Single(attribute => attribute is not null)!;
        Assert.Equal(AuthorizationLevel.Function, trigger.AuthLevel);
        Assert.Equal(route, trigger.Route);
        Assert.Equal(new[] { "get" }, trigger.Methods);
    }

    [Fact]
    public async Task ListBooks_NoActiveBooks_ReturnsOkEmptyArray()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.Add(new Book { Title = "Hidden", Author = "Author", IsActive = false });
        await database.Db.SaveChangesAsync();

        var functions = new BooksFunctions(new BookQueries(database.Db));
        var result = await functions.ListBooks(new DefaultHttpContext().Request, default);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Empty(Assert.IsType<List<Book>>(ok.Value));
    }

    [Fact]
    public async Task GetBook_MissingId_ReturnsNotFound()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var functions = new BooksFunctions(new BookQueries(database.Db));

        var result = await functions.GetBook(new DefaultHttpContext().Request, 0, default);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetBook_ExistingInactiveBook_ReturnsBook()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = new Book { Title = "Hidden", Author = "Author", IsActive = false };
        database.Db.Books.Add(book);
        await database.Db.SaveChangesAsync();
        var functions = new BooksFunctions(new BookQueries(database.Db));

        var result = await functions.GetBook(new DefaultHttpContext().Request, book.Id, default);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(book.Id, Assert.IsType<Book>(ok.Value).Id);
    }
}
