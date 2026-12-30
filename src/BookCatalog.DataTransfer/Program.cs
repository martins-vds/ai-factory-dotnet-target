using System.Text.Json;
using BookCatalog.DataTransfer;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.FileIO;
using YamlDotNet.Core;

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("ConnectionStrings__BookCatalog is required.");
    return 1;
}

try
{
    var transfer = new BooksTransfer(connectionString, ".migration/data/mapping.yaml");
    return await new TransferCommand(transfer).RunAsync(args, Console.Out);
}
catch (Exception error) when (error is ArgumentException or IOException or SqlException or FormatException or MalformedLineException
    or InvalidOperationException or JsonException or YamlException or KeyNotFoundException or InvalidCastException)
{
    Console.Error.WriteLine("Data transfer failed. Check the command, mapping, manifest and provisioned Books schema.");
    return 1;
}
