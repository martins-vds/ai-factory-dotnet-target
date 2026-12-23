using BookCatalog.SpecReset;

namespace BookCatalog.Functions.Tests;

public class ResetSafetyTests
{
    [Theory]
    [InlineData("Server=remote.example;Database=BookCatalogSpec")]
    [InlineData("Server=localhost;Database=BookCatalog")]
    [InlineData("Server=127.0.0.1.evil.example;Database=BookCatalogSpec")]
    [InlineData("Server=localhost;Database=BookCatalogSpec;Failover Partner=remote.example")]
    [InlineData("Server=localhost;Database=BookCatalogSpec;AttachDbFilename=other.mdf")]
    public void ValidateConnection_RejectsUnsafeTargets(string connectionString)
    {
        Assert.Throws<InvalidOperationException>(() => ResetSafety.ValidateConnection(connectionString));
    }

    [Theory]
    [InlineData("Server=localhost;Database=BookCatalogSpec")]
    [InlineData("Server=127.0.0.1,1433;Database=BookCatalogSpec")]
    [InlineData("Server=[::1],1433;Database=BookCatalogSpec")]
    [InlineData("Server=::1;Database=BookCatalogSpec")]
    public void ValidateConnection_AllowsLoopbackSpecDatabase(string connectionString)
    {
        ResetSafety.ValidateConnection(connectionString);
    }
}
