using System.Net;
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

public class BooksEditDeleteFunctionsTests
{
    [Theory]
    [InlineData(nameof(BooksEditDeleteFunctions.EditBook), "put")]
    [InlineData(nameof(BooksEditDeleteFunctions.DeleteBook), "delete")]
    public void BookMutation_RequiresFunctionAuthorization(string method, string verb)
    {
        var trigger = typeof(BooksEditDeleteFunctions).GetMethod(method)!
            .GetParameters().Select(parameter => parameter.GetCustomAttribute<HttpTriggerAttribute>())
            .Single(attribute => attribute is not null)!;
        Assert.Equal(AuthorizationLevel.Function, trigger.AuthLevel);
        Assert.Equal("books/{id:int}", trigger.Route);
        Assert.Equal([verb], trigger.Methods!);
    }

    [Fact]
    public async Task EditBook_MissingBook_ReturnsNotFound()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"title":"Missing","author":"Writer"}"""));

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db)).EditBook(request, 123, default);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteBook_MissingBook_ReturnsNotFound()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db))
            .DeleteBook(new DefaultHttpContext().Request, 123, default);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task EditBook_NullOptionalValuesAndActive_UpdatesBook()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Original", Author = "Writer", ISBN = "X", PublishedYear = 2000 });
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"title":"Nulls","author":"Writer","isbn":null,"publishedYear":null,"isActive":true}"""));

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db)).EditBook(request, book.Id, default);

        var updated = Assert.IsType<Book>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Null(updated.ISBN);
        Assert.Null(updated.PublishedYear);
        Assert.True(updated.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{\"title\":")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{\"isActive\":\"wrong\"}")]
    public async Task EditBook_InvalidJson_ReturnsProblemWithoutChangingBook(string json)
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Original", Author = "Writer" });
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db)).EditBook(request, book.Id, default);

        var badRequest = Assert.IsAssignableFrom<BadRequestObjectResult>(result);
        Assert.Contains("application/problem+json", badRequest.ContentTypes);
        var problem = Assert.IsType<ProblemDetails>(badRequest.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("Invalid JSON request body.", problem.Title);
        Assert.Equal("Original", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);
    }

    [Fact]
    public async Task EditBook_InvalidFields_ReturnsSharedErrorsWithoutChangingBook()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Original", Author = "Writer" });
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"isbn":"12345678901234","publishedYear":1799}"""));

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db)).EditBook(request, book.Id, default);

        var badRequest = Assert.IsAssignableFrom<BadRequestObjectResult>(result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal(["The Title field is required."], problem.Errors["title"]);
        Assert.Equal(["The Author field is required."], problem.Errors["author"]);
        Assert.Equal(["The field ISBN must be a string with a maximum length of 13."], problem.Errors["isbn"]);
        Assert.Equal(["The field Published Year must be between 1800 and 2100."], problem.Errors["publishedYear"]);
        Assert.Equal("Original", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);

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
    public async Task EditBook_ValidRequest_UpdatesEditableFieldsAndPreservesCreatedDate()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Original", Author = "Writer", IsActive = true });
        var createdDate = book.CreatedDate;
        var request = new DefaultHttpContext().Request;
        request.Body = new MemoryStream(Encoding.UTF8.GetBytes(
            """{"id":-123,"createdDate":"1900-01-01","unknownField":1,"title":"Edited + & = % café","author":"Writer & Co","isbn":"X-1","publishedYear":1800}"""));

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db)).EditBook(request, book.Id, default);

        var updated = Assert.IsType<Book>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(book.Id, updated.Id);
        Assert.Equal(createdDate, updated.CreatedDate);
        Assert.Equal("Edited + & = % café", updated.Title);
        Assert.Equal("Writer & Co", updated.Author);
        Assert.Equal("X-1", updated.ISBN);
        Assert.Equal(1800, updated.PublishedYear);
        Assert.False(updated.IsActive);
        var stored = await database.Db.Books.AsNoTracking().SingleAsync();
        Assert.Equal(updated.Title, stored.Title);
        Assert.Equal(createdDate, stored.CreatedDate);
    }

    [Fact]
    public async Task EditBook_WithoutFunctionKeyReturnsUnauthorizedAndWithoutAuthUpdatesBook()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Original", Author = "Writer" });
        await using var authenticatedHost = await BookCatalogHttpHost.StartAsync(database.ConnectionString, enableAuth: true);
        const string payload = """{"title":"Authorized edit","author":"Writer"}""";

        using var response = await authenticatedHost.Client.PutAsync(
            $"/api/books/{book.Id}",
            new StringContent(payload, Encoding.UTF8, "application/json"));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        BookCatalogHttpHost.AssertNoExceptionDetails(body);
        Assert.Equal("Original", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);

        await using var unauthenticatedHost = await BookCatalogHttpHost.StartAsync(database.ConnectionString, enableAuth: false);
        using var successfulResponse = await unauthenticatedHost.Client.PutAsync(
            $"/api/books/{book.Id}",
            new StringContent(payload, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.OK, successfulResponse.StatusCode);
        Assert.Equal("Authorized edit", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);
    }

    [Fact]
    public async Task DeleteBook_ExistingBook_DeletesAndReturnsNoContent()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Delete me", Author = "Writer" });

        var result = await new BooksEditDeleteFunctions(new BookMutations(database.Db))
            .DeleteBook(new DefaultHttpContext().Request, book.Id, default);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task DeleteBook_WithoutFunctionKeyReturnsUnauthorizedAndWithoutAuthDeletesBook()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        var book = await new BookMutations(database.Db).CreateAsync(new Book { Title = "Keep me", Author = "Writer" });
        await using var authenticatedHost = await BookCatalogHttpHost.StartAsync(database.ConnectionString, enableAuth: true);
        var path = $"/api/books/{book.Id}";

        using var response = await authenticatedHost.Client.DeleteAsync(path);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        BookCatalogHttpHost.AssertNoExceptionDetails(body);
        Assert.Equal("Keep me", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);

        await using var unauthenticatedHost = await BookCatalogHttpHost.StartAsync(database.ConnectionString, enableAuth: false);
        using var successfulResponse = await unauthenticatedHost.Client.DeleteAsync(path);

        Assert.Equal(HttpStatusCode.NoContent, successfulResponse.StatusCode);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());
    }
}
