using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace BookCatalog.DataTransfer;

public sealed class TransferCommand(BooksTransfer transfer)
{
    public async Task<int> RunAsync(string[] args, TextWriter output)
    {
        switch (args)
        {
            case ["load", var directory]:
                await transfer.LoadAsync(directory);
                return 0;
            case ["export", "--format", "json"]:
                await output.WriteLineAsync(JsonSerializer.Serialize(await transfer.ReadAsync()));
                return 0;
            case ["export", "--out", var directory]:
                await ExportCsvAsync(directory, await transfer.ReadAsync());
                return 0;
            default:
                throw new ArgumentException("Use load <snapshot-directory>, export --format json, or export --out <directory>.");
        }
    }

    private static async Task ExportCsvAsync(string directory, IReadOnlyList<BookRow> books)
    {
        var strings = books.SelectMany(book => new[] { book.Title, book.Author, book.ISBN }).ToHashSet();
        var nullMarker = "\\N";
        while (strings.Contains(nullMarker))
        {
            nullMarker += "_";
        }
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "Books.csv");
        await using (var writer = new StreamWriter(path, false, new UTF8Encoding(false)))
        {
            await writer.WriteLineAsync(string.Join(",", TransferMapping.Columns));
            foreach (var book in books)
            {
                string[] values =
                [
                    book.Id.ToString(CultureInfo.InvariantCulture), book.Title, book.Author, book.ISBN ?? nullMarker,
                    book.PublishedYear?.ToString(CultureInfo.InvariantCulture) ?? nullMarker,
                    book.IsActive.ToString(), book.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture)
                ];
                await writer.WriteLineAsync(string.Join(",", values.Select(Quote)));
            }
        }
        var manifest = new
        {
            source = new { engine = "sqlserver" },
            taken_at = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
            @null = nullMarker,
            tables = new Dictionary<string, object>
            {
                ["Books"] = new
                {
                    rows = books.Count,
                    sha256 = Convert.ToHexString(
                    SHA256.HashData(await File.ReadAllBytesAsync(path))).ToLowerInvariant()
                }
            }
        };
        await File.WriteAllTextAsync(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(manifest));
    }

    private static string Quote(string value) =>
        value.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
