using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Errors;

/// <summary>The single error shape returned by the API. Errors holds messages per field, if any.</summary>
public record ErrorResponse(
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IDictionary<string, string[]>? Errors = null)
{
    public static IActionResult FromModelState(ActionContext context)
    {
        var invalid = context.ModelState.Where(entry => entry.Value!.Errors.Count > 0).ToList();

        // Keys starting with "$" are JSON properties that could not be read. The other entries are then just noise.
        var unreadable = invalid.Where(entry => entry.Key.StartsWith('$')).ToList();
        var errors = unreadable.Count > 0
            ? unreadable.ToDictionary(
                entry => entry.Key == "$" ? "body" : entry.Key[2..],
                _ => new[] { "The value is missing or has the wrong format." })
            : invalid.ToDictionary(
                entry => JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                entry => entry.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        return new BadRequestObjectResult(new ErrorResponse("Please check the highlighted fields.", errors));
    }

    /// <summary>Gives a body to responses that only have a status code, such as 401 and 403.</summary>
    public static Task WriteForStatusCodeAsync(StatusCodeContext context)
    {
        var response = context.HttpContext.Response;
        return response.WriteAsJsonAsync(new ErrorResponse(response.StatusCode switch
        {
            StatusCodes.Status401Unauthorized => "You need to sign in.",
            StatusCodes.Status403Forbidden => "You do not have permission to do this.",
            StatusCodes.Status404NotFound => "The resource was not found.",
            _ => "The request could not be processed."
        }));
    }
}
