using System.Data;
using Microsoft.Data.SqlClient;

namespace BookCatalog.DataTransfer;

public sealed record BookRow(
    int Id, string Title, string Author, string? ISBN, int? PublishedYear, bool IsActive, DateTime CreatedDate);

public sealed class BooksTransfer(string connectionString, string mappingPath)
{
    public async Task LoadAsync(string snapshotDirectory)
    {
        TransferMapping.Validate(mappingPath);
        var books = SnapshotReader.Read(snapshotDirectory);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        await ExecuteAsync(connection, transaction, "DELETE FROM [dbo].[Books] WITH (TABLOCKX)");
        await ExecuteAsync(connection, transaction, "SET IDENTITY_INSERT [dbo].[Books] ON");
        try
        {
            foreach (var book in books)
            {
                await InsertAsync(connection, transaction, book);
            }
        }
        finally
        {
            await ExecuteAsync(connection, transaction, "SET IDENTITY_INSERT [dbo].[Books] OFF");
        }
        await using var reseed = new SqlCommand("""
            IF @maximum IS NOT NULL OR EXISTS (
                SELECT 1 FROM sys.identity_columns
                WHERE object_id = OBJECT_ID(N'dbo.Books') AND last_value IS NOT NULL)
            BEGIN
                DECLARE @seed int = ISNULL(@maximum, 0);
                DBCC CHECKIDENT ('dbo.Books', RESEED, @seed) WITH NO_INFOMSGS;
            END
            """, connection, transaction);
        reseed.Parameters.Add("@maximum", SqlDbType.Int).Value =
            (object?)books.Select(book => (int?)book.Id).Max() ?? DBNull.Value;
        await reseed.ExecuteNonQueryAsync();
        await transaction.CommitAsync();
    }

    public async Task<IReadOnlyList<BookRow>> ReadAsync()
    {
        TransferMapping.Validate(mappingPath);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT [Id], [Title], [Author], [ISBN], [PublishedYear], [IsActive], [CreatedDate]
            FROM [dbo].[Books] ORDER BY [Id]
            """, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var books = new List<BookRow>();
        while (await reader.ReadAsync())
        {
            books.Add(new BookRow(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetInt32(4), reader.GetBoolean(5), reader.GetDateTime(6)));
        }
        return books;
    }

    private static async Task InsertAsync(SqlConnection connection, SqlTransaction transaction, BookRow book)
    {
        await using var command = new SqlCommand("""
            INSERT INTO [dbo].[Books] ([Id], [Title], [Author], [ISBN], [PublishedYear], [IsActive], [CreatedDate])
            VALUES (@id, @title, @author, @isbn, @year, @active, @created)
            """, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = book.Id;
        command.Parameters.Add("@title", SqlDbType.NVarChar, -1).Value = book.Title;
        command.Parameters.Add("@author", SqlDbType.NVarChar, -1).Value = book.Author;
        command.Parameters.Add("@isbn", SqlDbType.NVarChar, -1).Value = (object?)book.ISBN ?? DBNull.Value;
        command.Parameters.Add("@year", SqlDbType.Int).Value = (object?)book.PublishedYear ?? DBNull.Value;
        command.Parameters.Add("@active", SqlDbType.Bit).Value = book.IsActive;
        command.Parameters.Add("@created", SqlDbType.DateTime2).Value = book.CreatedDate;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task ExecuteAsync(SqlConnection connection, SqlTransaction transaction, string sql)
    {
        await using var command = new SqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync();
    }
}
