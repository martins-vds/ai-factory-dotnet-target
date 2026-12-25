using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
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
    public async Task CreateBook_WithoutFunctionKeyReturnsUnauthorizedAndDoesNotPersist()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        await using var host = await BookCatalogHttpHost.StartAsync(database.ConnectionString);
        const string payload = """{"title":"Unauthorized","author":"Writer"}""";

        using var response = await host.Client.PostAsync(
            "/api/books",
            new StringContent(payload, Encoding.UTF8, "application/json"));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        BookCatalogHttpHost.AssertNoExceptionDetails(body);
        Assert.Empty(await database.Db.Books.AsNoTracking().ToListAsync());

        using var keyedRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"/api/books?code={Uri.EscapeDataString(host.FunctionKey)}")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };
        using var keyedResponse = await host.Client.SendAsync(keyedRequest);

        Assert.Equal(HttpStatusCode.Created, keyedResponse.StatusCode);
        Assert.Equal("Unauthorized", (await database.Db.Books.AsNoTracking().SingleAsync()).Title);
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

internal sealed class BookCatalogHttpHost : IAsyncDisposable
{
    private readonly Process _host;
    private readonly string _workingDirectory;

    public HttpClient Client { get; }
    public string FunctionKey { get; }

    private BookCatalogHttpHost(Process host, string workingDirectory, HttpClient client, string functionKey)
    {
        _host = host;
        _workingDirectory = workingDirectory;
        Client = client;
        FunctionKey = functionKey;
    }

    public static async Task<BookCatalogHttpHost> StartAsync(string connectionString)
    {
        var workingDirectory = Path.Combine(Path.GetTempPath(), $"bookcatalog-host-{Guid.NewGuid():N}");
        CreatePrivateDirectory(workingDirectory);
        CopyFunctionApp(workingDirectory);
        var secretsDirectory = Path.Combine(workingDirectory, "secrets");
        CreatePrivateDirectory(secretsDirectory);
        var (masterKey, _) = await WriteHostSecretsAsync(secretsDirectory);

        var port = GetAvailablePort();
        var start = new ProcessStartInfo("func")
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("start");
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--enableAuth");
        start.ArgumentList.Add("--port");
        start.ArgumentList.Add(port.ToString(System.Globalization.CultureInfo.InvariantCulture));
        start.Environment["ConnectionStrings__BookCatalog"] = connectionString;
        start.Environment["FUNCTIONS_WORKER_RUNTIME"] = "dotnet-isolated";
        start.Environment["AzureWebJobsSecretStorageType"] = "files";
        start.Environment["FUNCTIONS_SECRETS_PATH"] = secretsDirectory;
        start.Environment["AzureFunctionsWebHost__SecretsPath"] = secretsDirectory;

        var host = Process.Start(start) ?? throw new InvalidOperationException("Could not start Functions host.");
        host.BeginOutputReadLine();
        host.BeginErrorReadLine();
        var client = new HttpClient
        {
            BaseAddress = new Uri($"http://127.0.0.1:{port}"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        try
        {
            await WaitForHostAsync(host, client);
            var functionKey = await GetFunctionKeyAsync(client, masterKey);
            return new BookCatalogHttpHost(host, workingDirectory, client, functionKey);
        }
        catch
        {
            client.Dispose();
            await StopHostAsync(host);
            Directory.Delete(workingDirectory, true);
            throw;
        }
    }

    public static void AssertNoExceptionDetails(string body)
    {
        Assert.DoesNotContain("Exception", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" at ", body, StringComparison.Ordinal);
    }

    private static void CreatePrivateDirectory(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(path);
            return;
        }

        Directory.CreateDirectory(
            path,
            UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    private static string CreateEphemeralKey()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static async Task<(string MasterKey, string FunctionKey)> WriteHostSecretsAsync(string secretsDirectory)
    {
        var masterKey = CreateEphemeralKey();
        var functionKey = CreateEphemeralKey();
        var secrets = new
        {
            masterKey = new { name = "_master", value = masterKey, encrypted = false },
            functionKeys = new[] { new { name = "default", value = functionKey, encrypted = false } },
            systemKeys = Array.Empty<object>()
        };
        var path = Path.Combine(secretsDirectory, "host.json");
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(secrets));
        return (masterKey, functionKey);
    }

    private static async Task<string> GetFunctionKeyAsync(HttpClient client, string masterKey)
    {
        var path = $"/admin/host/keys?code={Uri.EscapeDataString(masterKey)}";
        using var response = await client.GetAsync(path);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            throw new InvalidOperationException(
                $"Functions host did not accept its temporary master key (HTTP {(int)response.StatusCode}).");
        }

        using var keys = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        foreach (var key in keys.RootElement.GetProperty("functionKeys").EnumerateArray())
        {
            if (key.GetProperty("name").GetString() == "default")
            {
                return key.GetProperty("value").GetString()
                    ?? throw new InvalidOperationException("Functions host returned an empty generated function key.");
            }
        }

        throw new InvalidOperationException("Functions host did not provide its default function key.");
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await StopHostAsync(_host);
        Directory.Delete(_workingDirectory, true);
    }

    private static void CopyFunctionApp(string destination)
    {
        var source = Path.GetFullPath(
            "../../../../../src/BookCatalog.Functions/bin/Debug/net11.0", AppContext.BaseDirectory);
        foreach (var directory in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
        {
            Directory.CreateDirectory(Path.Combine(destination, Path.GetRelativePath(source, directory)));
        }
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            File.Copy(file, Path.Combine(destination, Path.GetRelativePath(source, file)));
        }
        File.Copy(typeof(Book).Assembly.Location, Path.Combine(destination, "BookCatalog.Functions.dll"), true);
    }

    private static int GetAvailablePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static async Task WaitForHostAsync(Process host, HttpClient client)
    {
        var deadline = DateTime.UtcNow.AddSeconds(90);
        while (DateTime.UtcNow < deadline && !host.HasExited)
        {
            try
            {
                using var response = await client.GetAsync("/api/books");
                if (response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Unauthorized)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException)
            {
            }
            await Task.Delay(500);
        }
        throw new InvalidOperationException("Functions host did not become ready.");
    }

    private static async Task StopHostAsync(Process host)
    {
        if (!host.HasExited)
        {
            host.Kill(entireProcessTree: true);
            await host.WaitForExitAsync();
        }
        host.Dispose();
    }
}
