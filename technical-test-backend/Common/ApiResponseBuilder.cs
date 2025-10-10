using Microsoft.AspNetCore.Mvc;

namespace technical_test_backend.Common;

public class ApiResponseBuilder
{
    public static ActionResult<ApiResponse<T>> BuildResponse<T>(T data, int statusCode = 200, string message = "Request succeeded")
    {
        var response = new ApiResponse<T>
        {
            Status = new Status
            {
                Code = statusCode,
                Message = message
            },
            Data = data
        };

        return new ObjectResult(response) { StatusCode = statusCode };
    }

    public static ActionResult<ApiResponse<T>> BuildErrorResponse<T>(List<string> errors, int statusCode = 400, string message = "Request failed")
    {
        var response = new ApiResponse<T>
        {
            Status = new Status
            {
                Code = statusCode,
                Message = message
            },
            Errors = errors
        };

        return new ObjectResult(response) { StatusCode = statusCode };
    }

    public static ActionResult<ApiResponse<T>> Created<T>(T data, string message = "Resource created successfully")
    {
        return BuildResponse(data, 201, message);
    }

    public static ActionResult<ApiResponse<T>> Ok<T>(T data, string message = "Request succeeded")
    {
        return BuildResponse(data, 200, message);
    }

    public static ActionResult<ApiResponse<T>> NotFound<T>(string message = "Resource not found")
    {
        return BuildErrorResponse<T>(new List<string> { message }, 404, message);
    }

    public static ActionResult<ApiResponse<T>> BadRequest<T>(List<string> errors, string message = "Bad request")
    {
        return BuildErrorResponse<T>(errors, 400, message);
    }
}
