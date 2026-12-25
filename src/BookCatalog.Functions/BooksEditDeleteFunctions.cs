using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace BookCatalog.Functions;

public sealed class BooksEditDeleteFunctions(BookMutations mutations)
{
    [Function(nameof(EditBook))]
    public async Task<IActionResult> EditBook(
        [HttpTrigger(AuthorizationLevel.Function, "put", Route = "books/{id:int}")] HttpRequest request,
        int id,
        CancellationToken cancellationToken)
    {
        EditBookRequest? input;
        try
        {
            input = await JsonSerializer.DeserializeAsync<EditBookRequest>(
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
            var book = await mutations.UpdateAsync(id, new Book
            {
                Title = input.Title!,
                Author = input.Author!,
                ISBN = input.ISBN,
                PublishedYear = input.PublishedYear,
                IsActive = input.IsActive
            }, cancellationToken);
            return book is null ? new NotFoundResult() : new OkObjectResult(book);
        }
        catch (BookValidationException exception)
        {
            return new ProblemResult(new ValidationProblemDetails(exception.Errors.ToDictionary())
            {
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [Function(nameof(DeleteBook))]
    public async Task<IActionResult> DeleteBook(
        [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "books/{id:int}")] HttpRequest request,
        int id,
        CancellationToken cancellationToken) =>
        await mutations.DeleteAsync(id, cancellationToken) ? new NoContentResult() : new NotFoundResult();

    private static BadRequestObjectResult InvalidJson() =>
        new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid JSON request body."
        });

    private sealed class ProblemResult : BadRequestObjectResult
    {
        private readonly ProblemDetails problem;

        public ProblemResult(ProblemDetails problem) : base(problem)
        {
            this.problem = problem;
            ContentTypes.Add("application/problem+json");
        }

        public override async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            response.StatusCode = StatusCodes.Status400BadRequest;
            response.ContentType = "application/problem+json";
            await JsonSerializer.SerializeAsync(response.Body, problem, problem.GetType(),
                JsonSerializerOptions.Web, context.HttpContext.RequestAborted);
        }
    }

    private sealed class EditBookRequest
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int? PublishedYear { get; set; }
        public bool IsActive { get; set; }
    }
}
