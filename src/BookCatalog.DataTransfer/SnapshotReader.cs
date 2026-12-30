using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.VisualBasic.FileIO;

namespace BookCatalog.DataTransfer;

internal static class SnapshotReader
{
    internal static IReadOnlyList<BookRow> Read(string directory)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "manifest.json")));
        var root = manifest.RootElement;
        var table = root.GetProperty("tables").GetProperty("Books");
        var bytes = File.ReadAllBytes(Path.Combine(directory, "Books.csv"));
        var checksum = Convert.ToHexString(SHA256.HashData(bytes));
        if (!string.Equals(checksum, table.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Books.csv differs from the manifest checksum.");
        }
        using var stream = new MemoryStream(bytes);
        using var parser = new TextFieldParser(stream, Encoding.UTF8)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");
        var header = parser.ReadFields() ?? throw new InvalidDataException("Books.csv requires a header.");
        if (header.Length != 7 || !header.ToHashSet().SetEquals(TransferMapping.Columns))
        {
            throw new InvalidDataException("Books.csv must contain all seven mapped columns exactly once.");
        }
        var nullMarker = root.GetProperty("null").GetString();
        var books = new List<BookRow>();
        while (!parser.EndOfData)
        {
            var row = parser.ReadFields()!;
            if (row.Length != header.Length)
            {
                throw new InvalidDataException("Books.csv row length differs from its header.");
            }
            string Value(string column) => row[Array.IndexOf(header, column)];
            string? Nullable(string column) => Value(column) == nullMarker ? null : Value(column);
            string Required(string column) => Nullable(column)
                ?? throw new InvalidDataException($"{column} cannot be NULL in the reviewed Books schema.");
            books.Add(new BookRow(
                int.Parse(Required("Id"), CultureInfo.InvariantCulture), Required("Title"), Required("Author"),
                Nullable("ISBN"),
                Nullable("PublishedYear") is { } year ? int.Parse(year, CultureInfo.InvariantCulture) : null,
                ParseBoolean(Required("IsActive")),
                DateTime.ParseExact(Required("CreatedDate"), ["yyyy-MM-dd'T'HH:mm:ss.FFFFFFF", "yyyy-MM-dd HH:mm:ss.FFFFFFF"],
                    CultureInfo.InvariantCulture, DateTimeStyles.None)));
        }
        if (books.Count != table.GetProperty("rows").GetInt32())
        {
            throw new InvalidDataException("Books.csv row count differs from the manifest.");
        }
        return books;
    }

    private static bool ParseBoolean(string value) => value.ToLowerInvariant() switch
    {
        "true" or "1" or "t" or "yes" or "y" => true,
        "false" or "0" or "f" or "no" or "n" => false,
        _ => throw new InvalidDataException("IsActive must be a boolean.")
    };
}
