using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace BookCatalog.SpecReset;

public static class ResetSafety
{
    public static void ValidateConnection(string connectionString)
    {
        var connection = new SqlConnectionStringBuilder(connectionString);
        if (!Regex.IsMatch(connection.DataSource, @"^(?:tcp:)?(?:localhost|127\.0\.0\.1|\[::1\]|::1)(?:,\d{1,5})?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
            || !connection.InitialCatalog.EndsWith("Spec", StringComparison.OrdinalIgnoreCase)
            || !string.IsNullOrEmpty(connection.FailoverPartner)
            || !string.IsNullOrEmpty(connection.AttachDBFilename))
        {
            throw new InvalidOperationException("Reset requires a loopback SQL Server and a database name ending in Spec.");
        }
    }
}
