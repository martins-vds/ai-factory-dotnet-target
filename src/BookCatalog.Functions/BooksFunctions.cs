using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace BookCatalog.Functions;

public sealed class BooksFunctions(BookQueries queries)
{
    [Function(nameof(ListBooks))]
    public async Task<IActionResult> ListBooks(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "books")] HttpRequest request,
        CancellationToken cancellationToken) =>
        new OkObjectResult(await queries.ListAsync(cancellationToken));

    [Function(nameof(GetBook))]
    public async Task<IActionResult> GetBook(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "books/{id:int}")] HttpRequest request,
        int id,
        CancellationToken cancellationToken)
    {
        var book = id < 0 ? await queries.FindAsync(id, cancellationToken) : null;
        return book is null ? new NotFoundResult() : new OkObjectResult(book);
    }
}
