using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Diagnostics;

namespace BookCatalog.DataTransfer.Tests;

public sealed class BooksTransferTests : IAsyncLifetime
{
    private readonly string database = $"BookCatalog{Guid.NewGuid():N}Spec";
    private string connectionString = "";
    private string masterConnectionString = "";
    private BooksTransfer transfer = null!;

    private static string Root
    {
        get
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "BookCatalog.slnx")))
            {
                directory = directory.Parent;
            }
            return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
        }
    }

    private static string Fixture => Path.Combine(Root, "tests", "BookCatalog.DataTransfer.Tests", "Fixtures");
    private static string Mapping => Path.Combine(Root, ".migration", "data", "mapping.yaml");

    public async Task InitializeAsync()
    {
        var builder = new SqlConnectionStringBuilder(
            Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog")
            ?? throw new InvalidOperationException("ConnectionStrings__BookCatalog is required."));
        if (builder.DataSource != "127.0.0.1,1433" || !builder.InitialCatalog.EndsWith("Spec", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Tests require the loopback Spec database service.");
        }
        builder.InitialCatalog = "master";
        masterConnectionString = builder.ConnectionString;
        await ExecuteAsync(masterConnectionString, $"CREATE DATABASE [{database}]");
        builder.InitialCatalog = database;
        connectionString = builder.ConnectionString;
        await ExecuteAsync(connectionString, await File.ReadAllTextAsync(
            Path.Combine(Root, "database", "migrations", "0001-books.up.sql")));
        transfer = new BooksTransfer(connectionString, Mapping);
    }

    [Fact]
    public async Task LoadAsync_Fixture_PreservesEveryMappedValue()
    {
        await transfer.LoadAsync(Fixture);

        var books = await transfer.ReadAsync();
        Assert.Equal(
            [
                new BookRow(11, "  A \"quoted\", title  ", "Åuthor", null, null, true,
                    new DateTime(2025, 3, 4, 5, 6, 7).AddTicks(1234567)),
                new BookRow(101, "Second book", "Other author", "", 2024, false,
                    new DateTime(2024, 12, 31, 23, 59, 58))
            ], books);
        Assert.All(books, book => Assert.Equal(DateTimeKind.Unspecified, book.CreatedDate.Kind));
    }

    [Fact]
    public async Task LoadAsync_RepeatedLoad_ReplacesRowsAndReseedsPastHighestId()
    {
        await transfer.LoadAsync(Fixture);
        var first = await transfer.ReadAsync();
        await ExecuteAsync(connectionString, """
            INSERT INTO [dbo].[Books] ([Title], [Author], [CreatedDate], [IsActive])
            VALUES ('not in snapshot', 'test', '2000-01-01', 1)
            """);

        await transfer.LoadAsync(Fixture);
        Assert.Equal(first, await transfer.ReadAsync());
        await ExecuteAsync(connectionString, """
            INSERT INTO [dbo].[Books] ([Title], [Author], [CreatedDate], [IsActive])
            VALUES ('new book', 'test', '2000-01-01', 1)
            """);
        Assert.Equal(102, (await transfer.ReadAsync())[^1].Id);
    }

    [Fact]
    public async Task LoadAsync_OdbcTimestampAndBitRepresentations_PreservesValues()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var csv = (await File.ReadAllTextAsync(Path.Combine(Fixture, "Books.csv")))
                .Replace("T05:", " 05:").Replace("T23:", " 23:").Replace(",True,", ",1,").Replace(",False,", ",0,");
            await File.WriteAllTextAsync(Path.Combine(directory, "Books.csv"), csv);
            var manifest = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(Fixture, "manifest.json")))!;
            manifest["tables"]!["Books"]!["sha256"] =
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv)));
            await File.WriteAllTextAsync(Path.Combine(directory, "manifest.json"), manifest.ToJsonString());

            await transfer.LoadAsync(directory);
            var books = await transfer.ReadAsync();
            Assert.Equal(new DateTime(2025, 3, 4, 5, 6, 7).AddTicks(1234567), books[0].CreatedDate);
            Assert.Equal(new DateTime(2024, 12, 31, 23, 59, 58), books[1].CreatedDate);
            Assert.True(books[0].IsActive);
            Assert.False(books[1].IsActive);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Theory]
    [InlineData("Id: Id", "Id: OtherId")]
    [InlineData("ISBN: ISBN", "ISBN: {from: ISBN, as: null_if_empty}")]
    [InlineData("CreatedDate: CreatedDate", "CreatedDate: {from: CreatedDate, as: timestamp}")]
    [InlineData("refs: {}", "refs: {Id: Books.Id}")]
    public async Task LoadAsync_UnruledMapping_RefusesBeforeChangingRows(string from, string to)
    {
        await transfer.LoadAsync(Fixture);
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            var mapping = Path.Combine(directory, "mapping.yaml");
            await File.WriteAllTextAsync(mapping, (await File.ReadAllTextAsync(Mapping)).Replace(from, to));
            var invalid = new BooksTransfer(connectionString, mapping);
            await Assert.ThrowsAsync<InvalidDataException>(() => invalid.LoadAsync(Fixture));
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Theory]
    [InlineData("checksum")]
    [InlineData("count")]
    [InlineData("boolean")]
    [InlineData("timestamp")]
    [InlineData("required-null")]
    [InlineData("duplicate")]
    [InlineData("length")]
    public async Task LoadAsync_InvalidSnapshot_RefusesWithoutPartialReplacement(string defect)
    {
        await transfer.LoadAsync(Fixture);
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            var csv = await File.ReadAllTextAsync(Path.Combine(Fixture, "Books.csv"));
            csv = defect switch
            {
                "boolean" => csv.Replace(",False,", ",unknown,"),
                "timestamp" => csv.Replace("2024-12-31T23:59:58", "2024-12-31T23:59:58+02:00"),
                "required-null" => csv.Replace("Second book", "\\N"),
                "duplicate" => csv.Replace("101,", "11,"),
                "length" => csv.Replace("Second book", new string('x', 201)),
                _ => csv
            };
            await File.WriteAllTextAsync(Path.Combine(directory, "Books.csv"), csv);
            var manifest = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(Fixture, "manifest.json")))!;
            manifest["tables"]!["Books"]!["sha256"] = defect == "checksum"
                ? new string('0', 64) : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv)));
            if (defect == "count")
            {
                manifest["tables"]!["Books"]!["rows"] = 3;
            }
            await File.WriteAllTextAsync(Path.Combine(directory, "manifest.json"), manifest.ToJsonString());

            var error = await Record.ExceptionAsync(() => transfer.LoadAsync(directory));
            Assert.NotNull(error);
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task LoadAsync_EmptySnapshotWithInvalidHeader_RefusesWithoutReplacingRows()
    {
        await transfer.LoadAsync(Fixture);
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            const string csv = "Id,Wrong,Author,ISBN,PublishedYear,IsActive,CreatedDate\n";
            await File.WriteAllTextAsync(Path.Combine(directory, "Books.csv"), csv);
            var manifest = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(Fixture, "manifest.json")))!;
            manifest["tables"]!["Books"]!["sha256"] = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv)));
            manifest["tables"]!["Books"]!["rows"] = 0;
            await File.WriteAllTextAsync(Path.Combine(directory, "manifest.json"), manifest.ToJsonString());

            await Assert.ThrowsAsync<InvalidDataException>(() => transfer.LoadAsync(directory));
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task LoadAsync_MissingSchema_RefusesRatherThanProvisioning()
    {
        await ExecuteAsync(connectionString, "DROP TABLE [dbo].[Books]");
        await Assert.ThrowsAsync<SqlException>(() => transfer.LoadAsync(Fixture));
        await Assert.ThrowsAsync<SqlException>(() => transfer.ReadAsync());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LoadAsync_EmptySnapshot_ClearsRowsAndAllowsTheNextIdentity(bool populated)
    {
        if (populated)
        {
            await transfer.LoadAsync(Fixture);
        }
        var directory = CreateTemporaryDirectory();
        try
        {
            const string csv = "Id,Title,Author,ISBN,PublishedYear,IsActive,CreatedDate\n";
            await File.WriteAllTextAsync(Path.Combine(directory, "Books.csv"), csv);
            var manifest = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(Fixture, "manifest.json")))!;
            manifest["tables"]!["Books"]!["sha256"] =
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv)));
            manifest["tables"]!["Books"]!["rows"] = 0;
            await File.WriteAllTextAsync(Path.Combine(directory, "manifest.json"), manifest.ToJsonString());

            await transfer.LoadAsync(directory);
            await transfer.LoadAsync(directory);
            Assert.Empty(await transfer.ReadAsync());
            await ExecuteAsync(connectionString, """
                INSERT INTO [dbo].[Books] ([Title], [Author], [CreatedDate], [IsActive])
                VALUES ('new book', 'test', '2000-01-01', 1)
                """);
            Assert.Equal(1, Assert.Single(await transfer.ReadAsync()).Id);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task Command_LoadAndJsonExport_UsesTheTransferBoundary()
    {
        var command = new TransferCommand(transfer);
        using var output = new StringWriter();
        Assert.Equal(0, await command.RunAsync(["load", Fixture], output));
        Assert.Equal(0, await command.RunAsync(["export", "--format", "json"], output));
        var books = JsonSerializer.Deserialize<BookRow[]>(output.ToString());
        Assert.Equal(await transfer.ReadAsync(), books);
        Assert.Contains("\"IsActive\":true", output.ToString());
        Assert.Contains("\"CreatedDate\":\"2025-03-04T05:06:07.1234567\"", output.ToString());
    }

    [Fact]
    public async Task Command_CsvExport_PreservesNullsAndQuotingAndCanBeReloaded()
    {
        await transfer.LoadAsync(Fixture);
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            using var output = new StringWriter();
            Assert.Equal(0, await new TransferCommand(transfer).RunAsync(["export", "--out", directory], output));
            var csv = await File.ReadAllTextAsync(Path.Combine(directory, "Books.csv"));
            Assert.Contains("\"  A \"\"quoted\"\", title  \"", csv);
            Assert.Contains(@"\N,\N,True,2025-03-04 05:06:07.1234567", csv);
            Assert.Contains("Other author,,2024,False,2024-12-31 23:59:58", csv);
            await transfer.LoadAsync(directory);
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task Command_CsvExport_LeadingCommaCanBeReloaded()
    {
        await transfer.LoadAsync(Fixture);
        await ExecuteAsync(connectionString, "UPDATE [dbo].[Books] SET [Title] = N',leading comma' WHERE [Id] = 11");
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            using var output = new StringWriter();
            Assert.Equal(0, await new TransferCommand(transfer).RunAsync(["export", "--out", directory], output));
            await transfer.LoadAsync(directory);
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task Command_CsvExport_LiteralNullMarker_RemainsText()
    {
        await transfer.LoadAsync(Fixture);
        await ExecuteAsync(connectionString, """
            UPDATE [dbo].[Books] SET [Title] = N'\N', [Author] = N'\N_' WHERE [Id] = 11;
            UPDATE [dbo].[Books] SET [ISBN] = N'\N' WHERE [Id] = 101;
            """);
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            using var output = new StringWriter();
            await new TransferCommand(transfer).RunAsync(["export", "--out", directory], output);
            await transfer.LoadAsync(directory);
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task Command_MalformedCsv_ReturnsCleanFailureWithoutChangingRows()
    {
        await transfer.LoadAsync(Fixture);
        var expected = await transfer.ReadAsync();
        var directory = CreateTemporaryDirectory();
        try
        {
            const string csv = "Id,Title,Author,ISBN,PublishedYear,IsActive,CreatedDate\n11,\"unterminated\n";
            await File.WriteAllTextAsync(Path.Combine(directory, "Books.csv"), csv);
            var manifest = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(Fixture, "manifest.json")))!;
            manifest["tables"]!["Books"]!["sha256"] =
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv)));
            await File.WriteAllTextAsync(Path.Combine(directory, "manifest.json"), manifest.ToJsonString());

            var start = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = Root,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            foreach (var argument in new[]
                { "run", "--no-build", "--project", "src/BookCatalog.DataTransfer", "--", "load", directory })
            {
                start.ArgumentList.Add(argument);
            }
            start.Environment["ConnectionStrings__BookCatalog"] = connectionString;
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            Assert.Equal(1, process.ExitCode);
            Assert.Empty(await stdout);
            Assert.StartsWith("Data transfer failed.", await stderr);
            Assert.DoesNotContain("Unhandled exception", await stderr);
            Assert.Equal(expected, await transfer.ReadAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    private static string CreateTemporaryDirectory() =>
        Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"BCD-102-{Guid.NewGuid():N}")).FullName;

    public async Task DisposeAsync()
    {
        SqlConnection.ClearAllPools();
        if (masterConnectionString.Length > 0)
        {
            await ExecuteAsync(masterConnectionString,
                $"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}]");
        }
    }

    private static async Task ExecuteAsync(string connection, string sql)
    {
        await using var db = new SqlConnection(connection);
        await db.OpenAsync();
        await using var command = new SqlCommand(sql, db);
        await command.ExecuteNonQueryAsync();
    }
}
