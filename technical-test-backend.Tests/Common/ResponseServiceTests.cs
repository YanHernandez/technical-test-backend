using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Common;

[TestFixture]
public class ResponseServiceTests
{
    private ResponseService _responseService = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _responseService = new ResponseService();
    }

    [Test]
    public void Created_WithData_ShouldReturn201Response()
    {
        // Arrange
        var testData = new TestData { Id = 1, Name = "Test" };
        var message = "Resource created";

        // Act
        var result = _responseService.Created(testData, message);

        // Assert
        result.Should().NotBeNull();
        var objectResult = result.Result as ObjectResult;
        objectResult.Should().NotBeNull();
        objectResult!.StatusCode.Should().Be(201);
        
        var response = objectResult.Value as ApiResponse<TestData>;
        response!.Status.Code.Should().Be(201);
        response.Status.Message.Should().Be(message);
        response.Data.Should().BeEquivalentTo(testData);
    }

    private class TestData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    [Test]
    public void Created_WithDefaultMessage_ShouldUseDefaultMessage()
    {
        // Arrange
        var testData = "test";

        // Act
        var result = _responseService.Created(testData);

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<string>;
        response!.Status.Message.Should().Be("Resource created successfully");
    }

    [Test]
    public void Ok_WithData_ShouldReturn200Response()
    {
        // Arrange
        var testData = new List<int> { 1, 2, 3 };
        var message = "Success";

        // Act
        var result = _responseService.Ok(testData, message);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(200);
        
        var response = objectResult.Value as ApiResponse<List<int>>;
        response!.Status.Code.Should().Be(200);
        response.Status.Message.Should().Be(message);
        response.Data.Should().BeEquivalentTo(testData);
    }

    [Test]
    public void Ok_WithDefaultMessage_ShouldUseDefaultMessage()
    {
        // Arrange
        var testData = 42;

        // Act
        var result = _responseService.Ok(testData);

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<int>;
        response!.Status.Message.Should().Be("Request succeeded");
    }

    [Test]
    public void Ok_WithoutData_ShouldReturnOkResult()
    {
        // Arrange
        var message = "Operation completed";

        // Act
        var result = _responseService.Ok(message);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(200);
        
        var value = okResult.Value;
        value.Should().NotBeNull();
    }

    [Test]
    public void Ok_WithoutDataDefaultMessage_ShouldUseDefaultMessage()
    {
        // Arrange & Act
        var result = _responseService.Ok();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(200);
    }

    [Test]
    public void NotFound_WithMessage_ShouldReturn404Response()
    {
        // Arrange
        var message = "Item not found";

        // Act
        var result = _responseService.NotFound<object>(message);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(404);
        
        var response = objectResult.Value as ApiResponse<object>;
        response!.Status.Code.Should().Be(404);
        response.Status.Message.Should().Be(message);
        response.Errors.Should().Contain(message);
        response.Data.Should().BeNull();
    }

    [Test]
    public void NotFound_WithDefaultMessage_ShouldUseDefaultMessage()
    {
        // Arrange & Act
        var result = _responseService.NotFound<string>();

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<string>;
        response!.Status.Message.Should().Be("Resource not found");
    }

    [Test]
    public void BadRequest_WithErrors_ShouldReturn400Response()
    {
        // Arrange
        var errors = new List<string> { "Error 1", "Error 2", "Error 3" };
        var message = "Validation failed";

        // Act
        var result = _responseService.BadRequest<object>(errors, message);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(400);
        
        var response = objectResult.Value as ApiResponse<object>;
        response!.Status.Code.Should().Be(400);
        response.Status.Message.Should().Be(message);
        response.Errors.Should().BeEquivalentTo(errors);
        response.Data.Should().BeNull();
    }

    [Test]
    public void BadRequest_WithDefaultMessage_ShouldUseDefaultMessage()
    {
        // Arrange
        var errors = new List<string> { "Error" };

        // Act
        var result = _responseService.BadRequest<object>(errors);

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<object>;
        response!.Status.Message.Should().Be("Bad request");
    }

    [Test]
    public void BadRequest_WithEmptyErrors_ShouldStillReturnResponse()
    {
        // Arrange
        var errors = new List<string>();

        // Act
        var result = _responseService.BadRequest<object>(errors);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(400);
        
        var response = objectResult.Value as ApiResponse<object>;
        response!.Errors.Should().BeEmpty();
    }
}
