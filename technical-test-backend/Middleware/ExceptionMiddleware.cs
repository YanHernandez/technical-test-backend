using System.Net;
using Newtonsoft.Json;
using technical_test_backend.Common;

namespace technical_test_backend.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (FormatException ex) when (ex.Message.Contains("hex string"))
        {
            await HandleExceptionAsync(context, "Invalid ID format. Must be a valid MongoDB ObjectId.", HttpStatusCode.BadRequest);
        }
        catch (NotFoundException ex)
        {
            await HandleExceptionAsync(context, ex.Message, HttpStatusCode.NotFound);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, string message, HttpStatusCode statusCode)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ApiResponse<object>
        {
            Status = new Status
            {
                Code = context.Response.StatusCode,
                Message = statusCode == HttpStatusCode.InternalServerError ?
                        "An internal server error occurred." : message
            },
            Errors = new List<string> { message }
        };

        await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
    }
}
