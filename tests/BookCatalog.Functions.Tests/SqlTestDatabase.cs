using BookCatalog.Functions;
using BookCatalog.SpecReset;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Functions.Tests;

public sealed class SqlTestDatabase : IAsyncDisposable
{
    public BookCatalogDbContext Db { get; }
    public string ConnectionString { get; }

    public SqlTestDatabase()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog")
            ?? throw new InvalidOperationException("ConnectionStrings__BookCatalog is required.");
        ResetSafety.ValidateConnection(connectionString);
        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = $"BookCatalog{Guid.NewGuid():N}Spec"
        };
        ConnectionString = builder.ConnectionString;
        var options = new DbContextOptionsBuilder<BookCatalogDbContext>().UseSqlServer(ConnectionString).Options;
        Db = new BookCatalogDbContext(options);
    }

    public async ValueTask DisposeAsync()
    {
        await Db.Database.EnsureDeletedAsync();
        await Db.DisposeAsync();
    }
}
