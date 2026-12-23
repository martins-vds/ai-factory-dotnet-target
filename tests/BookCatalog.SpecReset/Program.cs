using BookCatalog.SpecReset;

if (args.Length != 1)
{
    Console.Error.WriteLine("Provide one reset state: default.");
    return 1;
}

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__BookCatalog");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("ConnectionStrings__BookCatalog is required.");
    return 1;
}

try
{
    await ResetRunner.RunAsync(connectionString, args[0]);
    return 0;
}
catch (Exception error) when (error is ArgumentException or InvalidOperationException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
