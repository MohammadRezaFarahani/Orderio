using Admin.BuildingBlocks.Domain;
using Microsoft.AspNetCore.Http;

namespace Admin.BuildingBlocks.Presentation;

/// <summary>Maps application <see cref="Result"/>s to HTTP responses (RFC 9457 problem details on failure).</summary>
public static class ApiResults
{
    public static IResult Ok<T>(Result<T> result) => result.IsSuccess ? Results.Ok(result.Value) : Problem(result);

    public static IResult Created<T>(Result<T> result, Func<T, string> location) =>
        result.IsSuccess ? Results.Created(location(result.Value), result.Value) : Problem(result);

    public static IResult NoContent(Result result) => result.IsSuccess ? Results.NoContent() : Problem(result);

    public static IResult Problem(Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException("Can't convert a success result to a problem.");
        }

        var error = result.Error;
        var extensions = new Dictionary<string, object?> { ["code"] = error.Code };

        if (error is ValidationError validation)
        {
            extensions["errors"] = validation.Errors.Select(e => new { code = e.Code, description = e.Description });
        }

        return Results.Problem(
            title: Title(error.Type),
            detail: error is ValidationError ? null : error.Description,
            statusCode: StatusCode(error.Type),
            extensions: extensions);
    }

    private static int StatusCode(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        _ => StatusCodes.Status400BadRequest,
    };

    private static string Title(ErrorType type) => type switch
    {
        ErrorType.Validation => "Validation failed",
        ErrorType.NotFound => "Not found",
        ErrorType.Conflict => "Conflict",
        ErrorType.Unauthorized => "Unauthorized",
        ErrorType.Forbidden => "Forbidden",
        _ => "Request failed",
    };
}
