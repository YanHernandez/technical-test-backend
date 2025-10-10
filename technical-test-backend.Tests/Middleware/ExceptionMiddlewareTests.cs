using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using Newtonsoft.Json;
using technical_test_backend.Common;
using technical_test_backend.Middleware;

namespace technical_test_backend.Tests.Middleware;

[TestFixture]
public class ExceptionMiddlewareTests
{
    private Mock<RequestDelegate> _nextMock = null!;
    private DefaultHttpContext _httpContext = null!;
    private ExceptionMiddleware _middleware = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _nextMock = new Mock<RequestDelegate>();
        _httpContext = new DefaultHttpContext();
        _httpContext.Response.Body = new MemoryStream();
        _middleware = new ExceptionMiddleware(_nextMock.Object);
    }

    [Test]
    public async Task InvokeAsync_WithNoException_ShouldCallNext()
    {
        // Arrange
        _nextMock.Setup(next => next(_httpContext)).Returns(Task.CompletedTask);

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _nextMock.Verify(next => next(_httpContext), Times.Once);
        _httpContext.Response.StatusCode.Should().Be(200);
    }

    [Test]
    public async Task InvokeAsync_WithFormatExceptionForHex_ShouldReturn400()
    {
        // Arrange
        _nextMock.Setup(next => next(_httpContext))
            .ThrowsAsync(new FormatException("Invalid hex string format"));

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _httpContext.Response.StatusCode.Should().Be(400);
        _httpContext.Response.ContentType.Should().Be("application/json");

        _httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
        var response = JsonConvert.DeserializeObject<ApiResponse<object>>(responseBody);

        response.Should().NotBeNull();
        response!.Status.Code.Should().Be(400);
        response.Status.Message.Should().Be("Invalid ID format. Must be a valid MongoDB ObjectId.");
        response.Errors.Should().Contain("Invalid ID format. Must be a valid MongoDB ObjectId.");
    }

    [Test]
    public async Task InvokeAsync_WithNotFoundException_ShouldReturn404()
    {
        // Arrange
        var notFoundException = new NotFoundException("Property", "123");
        _nextMock.Setup(next => next(_httpContext))
            .ThrowsAsync(notFoundException);

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _httpContext.Response.StatusCode.Should().Be(404);
        _httpContext.Response.ContentType.Should().Be("application/json");

        _httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
        var response = JsonConvert.DeserializeObject<ApiResponse<object>>(responseBody);

        response.Should().NotBeNull();
        response!.Status.Code.Should().Be(404);
        response.Status.Message.Should().Be("Property with id 123 was not found.");
        response.Errors.Should().Contain("Property with id 123 was not found.");
    }

    [Test]
    public async Task InvokeAsync_WithGenericException_ShouldReturn500()
    {
        // Arrange
        var exception = new Exception("Something went wrong");
        _nextMock.Setup(next => next(_httpContext))
            .ThrowsAsync(exception);

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _httpContext.Response.StatusCode.Should().Be(500);
        _httpContext.Response.ContentType.Should().Be("application/json");

        _httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
        var response = JsonConvert.DeserializeObject<ApiResponse<object>>(responseBody);

        response.Should().NotBeNull();
        response!.Status.Code.Should().Be(500);
        response.Status.Message.Should().Be("An internal server error occurred.");
        response.Errors.Should().Contain("Something went wrong");
    }

    [Test]
    public async Task InvokeAsync_WithFormatExceptionNotHex_ShouldReturn500()
    {
        // Arrange
        _nextMock.Setup(next => next(_httpContext))
            .ThrowsAsync(new FormatException("Invalid format"));

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _httpContext.Response.StatusCode.Should().Be(500);
        _httpContext.Response.ContentType.Should().Be("application/json");

        _httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
        var response = JsonConvert.DeserializeObject<ApiResponse<object>>(responseBody);

        response.Should().NotBeNull();
        response!.Status.Code.Should().Be(500);
        response.Status.Message.Should().Be("An internal server error occurred.");
    }

    [Test]
    public async Task InvokeAsync_WithNullReferenceException_ShouldReturn500()
    {
        // Arrange
        _nextMock.Setup(next => next(_httpContext))
            .ThrowsAsync(new NullReferenceException("Object reference not set"));

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _httpContext.Response.StatusCode.Should().Be(500);

        _httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
        var response = JsonConvert.DeserializeObject<ApiResponse<object>>(responseBody);

        response!.Status.Message.Should().Be("An internal server error occurred.");
        response.Errors.Should().Contain("Object reference not set");
    }

    [Test]
    public async Task InvokeAsync_ResponseShouldBeValidJson()
    {
        // Arrange
        var exception = new Exception("Test exception");
        _nextMock.Setup(next => next(_httpContext))
            .ThrowsAsync(exception);

        // Act
        await _middleware.InvokeAsync(_httpContext);

        // Assert
        _httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(_httpContext.Response.Body).ReadToEndAsync();
        
        Action act = () => JsonConvert.DeserializeObject<ApiResponse<object>>(responseBody);
        act.Should().NotThrow();
    }
}
