using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace BookCatalog.Functions.Tests;

public class BooksSchemaMigrationTests
{
    [Fact]
    public async Task Scripts_UpDownUp_MatchEfCoreSchema()
    {
        await using var expected = new SqlTestDatabase();
        await using var actual = new SqlTestDatabase();
        await expected.Db.Database.EnsureCreatedAsync();
        await actual.Db.GetService<IRelationalDatabaseCreator>().CreateAsync();

        var expectedSchema = await ReadSchemaAsync(expected.ConnectionString);
        Assert.NotEqual("[]", expectedSchema.Columns);
        Assert.NotEqual("[]", expectedSchema.Indexes);

        await ApplyAsync(actual.ConnectionString, "0001-books.up.sql");
        await AssertSchemaAsync(expectedSchema, actual.ConnectionString);

        await ApplyAsync(actual.ConnectionString, "0001-books.down.sql");
        await using (var connection = new SqlConnection(actual.ConnectionString))
        {
            await connection.OpenAsync();
            await using var command = new SqlCommand("SELECT OBJECT_ID(N'[dbo].[Books]', N'U')", connection);
            Assert.Equal(DBNull.Value, await command.ExecuteScalarAsync());
        }

        await ApplyAsync(actual.ConnectionString, "0001-books.up.sql");
        await AssertSchemaAsync(expectedSchema, actual.ConnectionString);
    }

    private static async Task AssertSchemaAsync(
        (string Columns, string Indexes, string Checks) expected, string connectionString)
    {
        var actual = await ReadSchemaAsync(connectionString);
        Assert.Equal(expected.Columns, actual.Columns);
        Assert.Equal(expected.Indexes, actual.Indexes);
        Assert.Equal(expected.Checks, actual.Checks);
    }

    private static async Task ApplyAsync(string connectionString, string scriptName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "BookCatalog.slnx")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        var sql = await File.ReadAllTextAsync(Path.Combine(directory.FullName, "database", "migrations", scriptName));
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<(string Columns, string Indexes, string Checks)> ReadSchemaAsync(string connectionString)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        async Task<string> ReadAsync(string sql)
        {
            await using var command = new SqlCommand(sql, connection);
            return await command.ExecuteScalarAsync() as string ?? "[]";
        }

        var columns = await ReadAsync("""
            SELECT (SELECT c.name, SCHEMA_NAME(t.schema_id) AS type_schema, t.name AS type_name,
                   c.max_length, c.precision, c.scale, c.is_nullable, c.collation_name,
                   c.is_identity, ic.seed_value, ic.increment_value, c.is_computed,
                   cc.definition AS computed_definition, dc.definition AS default_definition,
                   c.is_sparse, c.is_rowguidcol, c.generated_always_type
            FROM sys.columns AS c
            JOIN sys.types AS t ON c.user_type_id = t.user_type_id
            LEFT JOIN sys.identity_columns AS ic ON ic.object_id = c.object_id AND ic.column_id = c.column_id
            LEFT JOIN sys.computed_columns AS cc ON cc.object_id = c.object_id AND cc.column_id = c.column_id
            LEFT JOIN sys.default_constraints AS dc ON dc.object_id = c.default_object_id
            WHERE c.object_id = OBJECT_ID(N'[dbo].[Books]', N'U')
            ORDER BY c.name
            FOR JSON PATH, INCLUDE_NULL_VALUES)
            """);
        var indexes = await ReadAsync("""
            SELECT (SELECT i.name, i.type, i.is_unique, i.is_primary_key, i.is_unique_constraint,
                   i.has_filter, i.filter_definition,
                   (SELECT c.name, ic.key_ordinal, ic.is_descending_key, ic.is_included_column
                    FROM sys.index_columns AS ic
                    JOIN sys.columns AS c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                    WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
                    ORDER BY ic.index_column_id
                    FOR JSON PATH, INCLUDE_NULL_VALUES) AS columns
            FROM sys.indexes AS i
            WHERE i.object_id = OBJECT_ID(N'[dbo].[Books]', N'U') AND i.index_id > 0
            ORDER BY i.name
            FOR JSON PATH, INCLUDE_NULL_VALUES)
            """);
        var checks = await ReadAsync("""
            SELECT (SELECT name, definition, is_disabled, is_not_trusted
            FROM sys.check_constraints
            WHERE parent_object_id = OBJECT_ID(N'[dbo].[Books]', N'U')
            ORDER BY name
            FOR JSON PATH, INCLUDE_NULL_VALUES)
            """);
        return (columns, indexes, checks);
    }
}
