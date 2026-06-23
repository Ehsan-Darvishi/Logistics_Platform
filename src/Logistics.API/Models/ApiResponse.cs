using Logistics.Application.Common;

namespace Logistics.API.Models;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }
    public string? ErrorCode { get; init; }

    public static ApiResponse<T> FromResult(Result<T> result) =>
        result.IsSuccess
            ? new ApiResponse<T> { Success = true, Data = result.Value }
            : new ApiResponse<T> { Success = false, Error = result.Error, ErrorCode = result.ErrorCode };

    public static ApiResponse<object> FromResult(Result result) =>
        result.IsSuccess
            ? new ApiResponse<object> { Success = true }
            : new ApiResponse<object> { Success = false, Error = result.Error, ErrorCode = result.ErrorCode };
}
