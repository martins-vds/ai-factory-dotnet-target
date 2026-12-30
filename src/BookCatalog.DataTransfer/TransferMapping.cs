using YamlDotNet.RepresentationModel;

namespace BookCatalog.DataTransfer;

internal static class TransferMapping
{
    internal static readonly string[] Columns =
        ["Id", "Title", "Author", "ISBN", "PublishedYear", "IsActive", "CreatedDate"];

    internal static void Validate(string path)
    {
        using var reader = File.OpenText(path);
        var yaml = new YamlStream();
        yaml.Load(reader);
        var root = (YamlMappingNode)yaml.Documents.Single().RootNode;
        var tables = (YamlSequenceNode)root["tables"];
        var table = (YamlMappingNode)tables.Children.Single();
        var columns = (YamlMappingNode)table["columns"];
        var key = (YamlSequenceNode)table["key"];
        if (root.Children.Count != 1 || table.Children.Count != 5
            || table["source"].ToString() != "Books" || table["target"].ToString() != "Books"
            || key.Children.Count != 1 || key.Children[0].ToString() != "Id"
            || ((YamlMappingNode)table["refs"]).Children.Count != 0
            || !columns.Children.Keys.Select(node => node.ToString()).ToHashSet().SetEquals(Columns))
        {
            throw new InvalidDataException("Mapping must preserve the Books table, Id key, seven columns and empty refs.");
        }
        foreach (var column in Columns)
        {
            var value = columns[column];
            var valid = column == "IsActive"
                ? value is YamlMappingNode transform && transform.Children.Count == 2
                    && transform["from"].ToString() == column && transform["as"].ToString() == "bool"
                : value is YamlScalarNode scalar && scalar.Value == column;
            if (!valid)
            {
                throw new InvalidDataException($"Unruled transform for {column}.");
            }
        }
    }
}
