using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using BookCatalog.Functions;

namespace BookCatalog.Functions.Tests;

public class BooksHttpTests
{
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

        var start = new ProcessStartInfo("func")
        {
            WorkingDirectory = Path.GetFullPath("../../../../../src/BookCatalog.Functions", AppContext.BaseDirectory),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("start");
        start.ArgumentList.Add("--port");
        start.ArgumentList.Add(port.ToString(System.Globalization.CultureInfo.InvariantCulture));
        start.Environment["ConnectionStrings__BookCatalog"] = database.ConnectionString;
        start.Environment["FUNCTIONS_WORKER_RUNTIME"] = "dotnet-isolated";

        using var host = Process.Start(start) ?? throw new InvalidOperationException("Could not start Functions host.");
        host.BeginOutputReadLine();
        host.BeginErrorReadLine();
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var deadline = DateTime.UtcNow.AddSeconds(90);
            while (DateTime.UtcNow < deadline && !host.HasExited)
            {
                try
                {
                    using var response = await client.GetAsync($"http://127.0.0.1:{port}/api/books");
                    if (response.IsSuccessStatusCode)
                    {
                        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                        Assert.Equal("[]", await response.Content.ReadAsStringAsync());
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
            throw new InvalidOperationException("Functions host did not return 200 for the empty-list request.");
        }
        finally
        {
            if (!host.HasExited)
            {
                host.Kill(entireProcessTree: true);
                await host.WaitForExitAsync();
            }
        }
    }
}
