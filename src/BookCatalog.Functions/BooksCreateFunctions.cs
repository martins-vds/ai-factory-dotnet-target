using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace BookCatalog.Functions;

public sealed class BooksCreateFunctions(BookMutations mutations)
{
    [Function(nameof(CreateBook))]
    public async Task<IActionResult> CreateBook(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "books")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        CreateBookRequest? input;
        try
        {
            input = await JsonSerializer.DeserializeAsync<CreateBookRequest>(
                request.Body, JsonSerializerOptions.Web, cancellationToken);
        }
        catch (JsonException)
        {
            return InvalidJson();
        }

        if (input is null)
        {
            return InvalidJson();
        }

        try
        {
            var book = await mutations.CreateAsync(new Book
            {
                Title = input.Title!,
                Author = input.Author!,
                ISBN = input.ISBN,
                PublishedYear = input.PublishedYear,
                IsActive = input.IsActive
            }, cancellationToken);
            return new CreatedResult($"/api/books/{book.Id}", book);
        }
        catch (BookValidationException exception)
        {
            var problem = new ValidationProblemDetails(exception.Errors.ToDictionary())
            {
                Status = StatusCodes.Status400BadRequest
            };
            var result = new BadRequestObjectResult(problem);
            result.ContentTypes.Add("application/problem+json");
            return result;
        }
    }

    private static BadRequestObjectResult InvalidJson()
    {
        var result = new BadRequestObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid JSON request body."
        });
        result.ContentTypes.Add("application/problem+json");
        return result;
    }

    private sealed class CreateBookRequest
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int? PublishedYear { get; set; }
        public bool IsActive { get; set; }
    }
}
