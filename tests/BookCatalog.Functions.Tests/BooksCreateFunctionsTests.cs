using System.Reflection;
using System.Text;
using BookCatalog.Functions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions.Tests;

public class BooksCreateFunctionsTests
{
    [Fact]
    public void CreateBook_RequiresFunctionAuthorization()
    {
        var trigger = typeof(BooksCreateFunctions).GetMethod(nameof(BooksCreateFunctions.CreateBook))!
            .GetParameters().Select(parameter => parameter.GetCustomAttribute<HttpTriggerAttribute>())
            .Single(attribute => attribute is not null)!;
        Assert.Equal(AuthorizationLevel.Function, trigger.AuthLevel);
        Assert.Equal("books", trigger.Route);
        Assert.Equal(new[] { "post" }, trigger.Methods);
    }

    [Fact]
    public async Task CreateBook_IgnoresServerFieldsAndUsesOmittedDefaults()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes(
            """{"id":"ignored","createdDate":{"ignored":true},"unknownField":1,"TITLE":"Defaults","author":"Writer"}"""));
        var before = DateTime.Now;

        var result = await new BooksCreateFunctions(new BookMutations(database.Db)).CreateBook(request, default);

        var created = Assert.IsType<CreatedResult>(result);
        var book = Assert.IsType<Book>(created.Value);
        Assert.True(book.Id > 0);
        Assert.Equal("Defaults", book.Title);
        Assert.Null(book.ISBN);
        Assert.Null(book.PublishedYear);
        Assert.False(book.IsActive);
        Assert.InRange(book.CreatedDate, before, DateTime.Now);
        Assert.Equal(book.Id, (await database.Db.Books.AsNoTracking().SingleAsync()).Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{\"title\":")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{\"isActive\":\"wrong\"}")]
    public async Task CreateBook_InvalidJson_ReturnsProblemWithoutPersisting(string json)
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));

        var result = await new BooksCreateFunctions(new BookMutations(database.Db)).CreateBook(request, default);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains("application/problem+json", badRequest.ContentTypes);
        Assert.IsType<ProblemDetails>(badRequest.Value);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task CreateBook_InvalidFields_ReturnsSharedValidationErrorsWithoutPersisting()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"isbn":"12345678901234","publishedYear":1799}"""));

        var result = await new BooksCreateFunctions(new BookMutations(database.Db)).CreateBook(request, default);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains("application/problem+json", badRequest.ContentTypes);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal(["The Title field is required."], problem.Errors["title"]);
        Assert.Equal(["The Author field is required."], problem.Errors["author"]);
        Assert.Equal(["The field ISBN must be a string with a maximum length of 13."], problem.Errors["isbn"]);
        Assert.Equal(["The field Published Year must be between 1800 and 2100."], problem.Errors["publishedYear"]);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task CreateBook_ValidRequest_ReturnsCreatedBookAndLocation()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"title":"Book","author":"Writer","isbn":"X","publishedYear":1800,"isActive":true}"""));
        var before = DateTime.Now;

        var result = await new BooksCreateFunctions(new BookMutations(database.Db)).CreateBook(request, default);

        var created = Assert.IsType<CreatedResult>(result);
        var book = Assert.IsType<Book>(created.Value);
        Assert.True(book.Id > 0);
        Assert.Equal($"/api/books/{book.Id}", created.Location);
        Assert.Equal("Book", book.Title);
        Assert.Equal("Writer", book.Author);
        Assert.Equal("X", book.ISBN);
        Assert.Equal(1800, book.PublishedYear);
        Assert.True(book.IsActive);
        Assert.InRange(book.CreatedDate, before, DateTime.Now);
        Assert.Equal(book.Id, (await database.Db.Books.AsNoTracking().SingleAsync()).Id);
    }
}
