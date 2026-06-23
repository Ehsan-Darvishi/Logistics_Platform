using FluentValidation;
using Logistics.API.Models;
using Logistics.Application.Common;

namespace Logistics.API.Extensions;

public static class ResultExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(ApiResponse<T>.FromResult(result));
        }

        return result.ErrorCode switch
        {
            "CUSTOMER_NOT_FOUND" or "COURIER_NOT_FOUND" or "ORDER_NOT_FOUND" =>
                Results.NotFound(ApiResponse<T>.FromResult(result)),
            "AUTH_INVALID_CREDENTIALS" =>
                Results.Json(ApiResponse<T>.FromResult(result), statusCode: StatusCodes.Status401Unauthorized),
            "AUTH_REGISTER_FAILED" or "AUTH_LOGIN_FAILED" =>
                Results.BadRequest(ApiResponse<T>.FromResult(result)),
            "INVALID_STATUS_TRANSITION" or "INVALID_ORDER_STATUS" or "COURIER_NOT_ASSIGNED" =>
                Results.BadRequest(ApiResponse<T>.FromResult(result)),
            "NO_AVAILABLE_COURIERS" =>
                Results.Json(ApiResponse<T>.FromResult(result), statusCode: StatusCodes.Status409Conflict),
            _ => Results.BadRequest(ApiResponse<T>.FromResult(result))
        };
    }

    public static async Task<IResult> ValidateAndExecuteAsync<TRequest, TResponse>(
        TRequest request,
        IValidator<TRequest> validator,
        Func<Task<Result<TResponse>>> action)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var error = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Results.BadRequest(new ApiResponse<TResponse>
            {
                Success = false,
                Error = error,
                ErrorCode = "VALIDATION_ERROR"
            });
        }

        return (await action()).ToHttpResult();
    }
}
