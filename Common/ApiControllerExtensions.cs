using Microsoft.AspNetCore.Mvc;

namespace TaskApi.Common;

/// <summary>
/// Extension methods for consistent API responses with proper HTTP status codes.
/// Controllers use these to avoid repeating ApiResponse generic types in return statements.
/// </summary>
public static class ApiControllerExtensions
{
    /// <summary>200 OK with data.</summary>
    public static IActionResult Success<T>(this ControllerBase controller, T data, string? message = null)
    {
        return controller.Ok(ApiResponse<T>.Ok(data, message));
    }

    /// <summary>201 Created with location and data.</summary>
    public static IActionResult SuccessCreated<T>(this ControllerBase controller, T data, string actionName, object routeValues, string? message = null)
    {
        return controller.CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, message));
    }

    /// <summary>404 Not Found with message.</summary>
    public static IActionResult NotFoundResult(this ControllerBase controller, string message)
    {
        return controller.NotFound(ApiResponse<object>.Fail(message));
    }

    /// <summary>200 OK with message only (e.g. delete).</summary>
    public static IActionResult SuccessMessage(this ControllerBase controller, string message)
    {
        return controller.Ok(ApiResponse<object>.Ok(null, message));
    }
}
