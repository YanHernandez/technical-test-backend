using Microsoft.AspNetCore.Mvc;

namespace technical_test_backend.Common;

public interface IResponseService
{
    ActionResult<ApiResponse<T>> Created<T>(
        T data,
        string message = "Resource created successfully"
    );
    ActionResult<ApiResponse<T>> Ok<T>(T data, string message = "Request succeeded");
    ActionResult Ok(string message = "Request succeeded");
    ActionResult<ApiResponse<T>> NotFound<T>(string message = "Resource not found");
    ActionResult<ApiResponse<T>> BadRequest<T>(List<string> errors, string message = "Bad request");
}

public class ResponseService : IResponseService
{
    public ActionResult<ApiResponse<T>> Created<T>(
        T data,
        string message = "Resource created successfully"
    )
    {
        return ApiResponseBuilder.Created(data, message);
    }

    public ActionResult<ApiResponse<T>> Ok<T>(T data, string message = "Request succeeded")
    {
        return ApiResponseBuilder.Ok(data, message);
    }

    public ActionResult Ok(string message = "Request succeeded")
    {
        return new OkObjectResult(new { status = new Status { Code = 200, Message = message } });
    }

    public ActionResult<ApiResponse<T>> NotFound<T>(string message = "Resource not found")
    {
        return ApiResponseBuilder.NotFound<T>(message);
    }

    public ActionResult<ApiResponse<T>> BadRequest<T>(
        List<string> errors,
        string message = "Bad request"
    )
    {
        return ApiResponseBuilder.BadRequest<T>(errors, message);
    }
}
