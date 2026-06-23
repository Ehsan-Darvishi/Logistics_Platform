using System.Net;
using System.Text.Json;
using Logistics.API.Models;

namespace Logistics.API.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception occurred while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new ApiResponse<object>
            {
                Success = false,
                Error = "An unexpected error occurred.",
                ErrorCode = "INTERNAL_SERVER_ERROR"
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
