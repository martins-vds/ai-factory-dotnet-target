using BookCatalog.Functions;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);
builder.ConfigureFunctionsWebApplication();
var connectionString = builder.Configuration.GetConnectionString("BookCatalog")
    ?? throw new InvalidOperationException("ConnectionStrings__BookCatalog is required.");
builder.Services.AddDbContext<BookCatalogDbContext>(options => options.UseInMemoryDatabase("BookCatalog"));
builder.Services.AddScoped<BookQueries>();
builder.Services.AddScoped<BookMutations>();
builder.Build().Run();
