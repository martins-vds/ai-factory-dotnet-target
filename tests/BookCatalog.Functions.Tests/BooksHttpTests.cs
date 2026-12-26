using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using BookCatalog.Functions;

namespace BookCatalog.Functions.Tests;

public class BooksHttpTests
{
    [Fact]
    public async Task WaitForHostAsync_DefaultProbe_InvokesBooksFunction()
    {
        using var host = Process.GetCurrentProcess();
        using var handler = new RecordingHandler();
        using var client = new HttpClient(handler);

        using var response = await WaitForHostAsync(host, client, Task.CompletedTask, 12345);

        Assert.Equal("/api/books", handler.RequestPath);
    }

    [Fact]
    public async Task HostStartup_DoesNotCreateSchemaOrSeed()
    {
        var baseConnection = Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog")
            ?? throw new InvalidOperationException("ConnectionStrings__BookCatalog is required.");
        var target = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(baseConnection);
        BookCatalog.SpecReset.ResetSafety.ValidateConnection(baseConnection);
        var databaseName = $"BookCatalog{Guid.NewGuid():N}Spec";
        target.InitialCatalog = databaseName;
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        using var hostPackage = new HostPackage();
        var start = CreateHostStartInfo(port, target.ConnectionString, hostPackage.Path);
        using var host = Process.Start(start) ?? throw new InvalidOperationException("Could not start Functions host.");
        var hostStarted = FunctionsHostReadiness.ObserveStartup(host);
        host.BeginErrorReadLine();
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            using var ready = await WaitForHostAsync(host, client, hostStarted, port, "/");

            var admin = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(baseConnection) { InitialCatalog = "master" };
            await using var connection = new Microsoft.Data.SqlClient.SqlConnection(admin.ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name = @name";
            command.Parameters.AddWithValue("@name", databaseName);

            Assert.Equal(0, Assert.IsType<int>(await command.ExecuteScalarAsync()));
        }
        finally
        {
            await StopHostAsync(host);
        }
    }

    [Fact]
    public async Task GetBooks_NoActiveBooks_Returns200AndEmptyJsonArray()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();
        database.Db.Books.Add(new Book { Title = "Hidden", Author = "Author", IsActive = false });
        await database.Db.SaveChangesAsync();

        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        using var hostPackage = new HostPackage();
        var start = CreateHostStartInfo(port, database.ConnectionString, hostPackage.Path);
        using var host = Process.Start(start) ?? throw new InvalidOperationException("Could not start Functions host.");
        var hostStarted = FunctionsHostReadiness.ObserveStartup(host);
        host.BeginErrorReadLine();
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            using var response = await WaitForHostAsync(host, client, hostStarted, port, "/api/books");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("[]", await response.Content.ReadAsStringAsync());
        }
        finally
        {
            await StopHostAsync(host);
        }
    }

    [Fact]
    public async Task GetBook_MissingId_Returns404WithEmptyBody()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();

        var port = GetAvailablePort();
        using var hostPackage = new HostPackage();
        using var host = Process.Start(
            CreateHostStartInfo(port, database.ConnectionString, hostPackage.Path))
            ?? throw new InvalidOperationException("Could not start Functions host.");
        var hostStarted = FunctionsHostReadiness.ObserveStartup(host);
        host.BeginErrorReadLine();
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            using var ready = await WaitForHostAsync(host, client, hostStarted, port);
            using var response = await client.GetAsync($"http://127.0.0.1:{port}/api/books/2147483647");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync());
        }
        finally
        {
            await StopHostAsync(host);
        }
    }

    [Fact]
    public async Task GetBook_NonIntegerId_DoesNotMatchRoute()
    {
        await using var database = new SqlTestDatabase();
        await database.Db.Database.EnsureCreatedAsync();

        var port = GetAvailablePort();
        using var hostPackage = new HostPackage();
        using var host = Process.Start(
            CreateHostStartInfo(port, database.ConnectionString, hostPackage.Path))
            ?? throw new InvalidOperationException("Could not start Functions host.");
        var hostStarted = FunctionsHostReadiness.ObserveStartup(host);
        host.BeginErrorReadLine();
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            using var ready = await WaitForHostAsync(host, client, hostStarted, port);
            using var response = await client.GetAsync($"http://127.0.0.1:{port}/api/books/abc");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
        finally
        {
            await StopHostAsync(host);
        }
    }

    [Fact]
    public async Task GetBook_UnhandledDatabaseFailure_Returns500WithoutExceptionDetails()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog")
            ?? throw new InvalidOperationException("ConnectionStrings__BookCatalog is required.");
        var port = GetAvailablePort();
        var unavailableDatabase = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString)
        {
            DataSource = $"127.0.0.1,{port}",
            ConnectTimeout = 1
        };

        var hostPort = GetAvailablePort();
        using var hostPackage = new HostPackage();
        using var host = Process.Start(
            CreateHostStartInfo(hostPort, unavailableDatabase.ConnectionString, hostPackage.Path))
            ?? throw new InvalidOperationException("Could not start Functions host.");
        var hostStarted = FunctionsHostReadiness.ObserveStartup(host);
        host.BeginErrorReadLine();
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            using var ready = await WaitForHostAsync(host, client, hostStarted, hostPort, expectServerError: true);
            using var response = await client.GetAsync($"http://127.0.0.1:{hostPort}/api/books/2147483647");
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.DoesNotContain("SqlException", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Exception", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain($"127.0.0.1,{port}", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(" at ", body, StringComparison.Ordinal);
        }
        finally
        {
            await StopHostAsync(host);
        }
    }

    private static int GetAvailablePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static ProcessStartInfo CreateHostStartInfo(int port, string connectionString, string workingDirectory)
    {
        var start = new ProcessStartInfo("func")
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("start");
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--verbose");
        start.ArgumentList.Add("--port");
        start.ArgumentList.Add(port.ToString(System.Globalization.CultureInfo.InvariantCulture));
        start.Environment["ConnectionStrings__BookCatalog"] = connectionString;
        start.Environment["FUNCTIONS_WORKER_RUNTIME"] = "dotnet-isolated";
        return start;
    }

    private static Task<HttpResponseMessage> WaitForHostAsync(
        Process host,
        HttpClient client,
        Task hostStarted,
        int port,
        string path = "/api/books",
        bool expectServerError = false)
        => FunctionsHostReadiness.WaitForHostAsync(
            host, client, hostStarted, $"http://127.0.0.1:{port}{path}",
            response => expectServerError
                ? response.StatusCode == HttpStatusCode.InternalServerError
                : path == "/" ? (int)response.StatusCode < 500 : response.StatusCode == HttpStatusCode.OK);

    private static async Task StopHostAsync(Process host)
    {
        if (!host.HasExited)
        {
            host.Kill(entireProcessTree: true);
            await host.WaitForExitAsync();
        }
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public string? RequestPath { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestPath = request.RequestUri!.AbsolutePath;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    private sealed class HostPackage : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"bookcatalog-host-{Guid.NewGuid():N}");

        public HostPackage()
        {
            var source = System.IO.Path.GetFullPath(
                "../../../../../src/BookCatalog.Functions/bin/Debug/net11.0", AppContext.BaseDirectory);
            foreach (var directory in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(System.IO.Path.Combine(Path, System.IO.Path.GetRelativePath(source, directory)));
            }
            Directory.CreateDirectory(Path);
            foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                File.Copy(file, System.IO.Path.Combine(Path, System.IO.Path.GetRelativePath(source, file)));
            }
            File.Copy(typeof(Book).Assembly.Location, System.IO.Path.Combine(Path, "BookCatalog.Functions.dll"), true);
        }

        public void Dispose() => Directory.Delete(Path, true);
    }
}
