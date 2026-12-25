using System.Reflection;
using System.Text;
using System.Text.Json;
using BookCatalog.Functions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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

        var badRequest = Assert.IsAssignableFrom<BadRequestObjectResult>(result);
        Assert.Contains("application/problem+json", badRequest.ContentTypes);
        var problem = Assert.IsType<ProblemDetails>(badRequest.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("Invalid JSON request body.", problem.Title);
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

        var badRequest = Assert.IsAssignableFrom<BadRequestObjectResult>(result);
        Assert.Contains("application/problem+json", badRequest.ContentTypes);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal(["The Title field is required."], problem.Errors["title"]);
        Assert.Equal(["The Author field is required."], problem.Errors["author"]);
        Assert.Equal(["The field ISBN must be a string with a maximum length of 13."], problem.Errors["isbn"]);
        Assert.Equal(["The field Published Year must be between 1800 and 2100."], problem.Errors["publishedYear"]);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMvcCore();
        await using var provider = services.BuildServiceProvider();
        request.HttpContext.RequestServices = provider;
        request.HttpContext.Response.Body = new MemoryStream();
        await badRequest.ExecuteResultAsync(new ActionContext(request.HttpContext, new RouteData(), new ActionDescriptor()));
        Assert.Equal("application/problem+json", request.HttpContext.Response.ContentType);
        Assert.Equal(StatusCodes.Status400BadRequest, request.HttpContext.Response.StatusCode);
        request.HttpContext.Response.Body.Position = 0;
        using var body = await JsonDocument.ParseAsync(request.HttpContext.Response.Body);
        Assert.Equal("The Title field is required.", body.RootElement.GetProperty("errors").GetProperty("title")[0].GetString());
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

    [Fact]
    public async Task CreateBook_ThenEditAndGetAcrossRequests_ReturnsSameCreatedDateString()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var options = new DbContextOptionsBuilder<BookCatalogDbContext>()
            .UseSqlServer(database.ConnectionString)
            .Options;

        int id;
        string createdDate;
        await using (var db = new BookCatalogDbContext(options))
        {
            var request = new DefaultHttpContext().Request;
            request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"title":"Book","author":"Writer"}"""));
            var result = await new BooksCreateFunctions(new BookMutations(db)).CreateBook(request, default);
            var book = Assert.IsType<Book>(Assert.IsType<CreatedResult>(result).Value);
            Assert.Equal(DateTimeKind.Unspecified, book.CreatedDate.Kind);
            id = book.Id;
            createdDate = CreatedDateJson(book);
        }

        string updatedDate;
        await using (var db = new BookCatalogDbContext(options))
        {
            var request = new DefaultHttpContext().Request;
            request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"title":"Edited","author":"Writer"}"""));
            var result = await new BooksEditDeleteFunctions(new BookMutations(db)).EditBook(request, id, default);
            var book = Assert.IsType<Book>(Assert.IsType<OkObjectResult>(result).Value);
            updatedDate = CreatedDateJson(book);
        }

        string fetchedDate;
        await using (var db = new BookCatalogDbContext(options))
        {
            var result = await new BooksFunctions(new BookQueries(db))
                .GetBook(new DefaultHttpContext().Request, id, default);
            var book = Assert.IsType<Book>(Assert.IsType<OkObjectResult>(result).Value);
            fetchedDate = CreatedDateJson(book);
        }

        Assert.Equal(createdDate, updatedDate);
        Assert.Equal(createdDate, fetchedDate);
    }

    private static string CreatedDateJson(Book book)
    {
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(book, JsonSerializerOptions.Web));
        return document.RootElement.GetProperty("createdDate").GetString()!;
    }
}
