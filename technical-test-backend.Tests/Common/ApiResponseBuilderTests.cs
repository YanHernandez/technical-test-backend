using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Common;

[TestFixture]
public class ApiResponseBuilderTests
{
    [Test]
    public void BuildResponse_WithValidData_ShouldReturnSuccessResponse()
    {
        // Arrange
        var testData = new TestData { Id = 1, Name = "Test" };
        var statusCode = 200;
        var message = "Success";

        // Act
        var result = ApiResponseBuilder.BuildResponse(testData, statusCode, message);

        // Assert
        result.Should().NotBeNull();
        var objectResult = result.Result as ObjectResult;
        objectResult.Should().NotBeNull();
        objectResult!.StatusCode.Should().Be(statusCode);
        
        var response = objectResult.Value as ApiResponse<TestData>;
        response.Should().NotBeNull();
        response!.Status.Code.Should().Be(statusCode);
        response.Status.Message.Should().Be(message);
        response.Data.Should().BeEquivalentTo(testData);
        response.Errors.Should().BeNull();
    }

    private class TestData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    [Test]
    public void BuildResponse_WithDefaultParameters_ShouldReturnDefaultValues()
    {
        // Arrange
        var testData = "test data";

        // Act
        var result = ApiResponseBuilder.BuildResponse(testData);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(200);
        
        var response = objectResult.Value as ApiResponse<string>;
        response!.Status.Code.Should().Be(200);
        response.Status.Message.Should().Be("Request succeeded");
        response.Data.Should().Be(testData);
    }

    [Test]
    public void BuildErrorResponse_WithErrors_ShouldReturnErrorResponse()
    {
        // Arrange
        var errors = new List<string> { "Error 1", "Error 2" };
        var statusCode = 400;
        var message = "Bad Request";

        // Act
        var result = ApiResponseBuilder.BuildErrorResponse<object>(errors, statusCode, message);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(statusCode);
        
        var response = objectResult.Value as ApiResponse<object>;
        response!.Status.Code.Should().Be(statusCode);
        response.Status.Message.Should().Be(message);
        response.Data.Should().BeNull();
        response.Errors.Should().BeEquivalentTo(errors);
    }

    [Test]
    public void Created_WithData_ShouldReturn201StatusCode()
    {
        // Arrange
        var testData = new TestData { Id = 1, Name = "Test" };
        var message = "Created successfully";

        // Act
        var result = ApiResponseBuilder.Created(testData, message);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(201);
        
        var response = objectResult.Value as ApiResponse<TestData>;
        response!.Status.Code.Should().Be(201);
        response.Status.Message.Should().Be(message);
        response.Data.Should().BeEquivalentTo(testData);
    }

    [Test]
    public void Created_WithDefaultMessage_ShouldReturnDefaultMessage()
    {
        // Arrange
        var testData = new TestData { Id = 1, Name = "Test" };

        // Act
        var result = ApiResponseBuilder.Created(testData);

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<TestData>;
        response!.Status.Message.Should().Be("Resource created successfully");
    }

    [Test]
    public void Ok_WithData_ShouldReturn200StatusCode()
    {
        // Arrange
        var testData = new List<int> { 1, 2, 3 };

        // Act
        var result = ApiResponseBuilder.Ok(testData);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(200);
        
        var response = objectResult.Value as ApiResponse<List<int>>;
        response!.Status.Code.Should().Be(200);
        response.Data.Should().BeEquivalentTo(testData);
    }

    [Test]
    public void NotFound_WithMessage_ShouldReturn404StatusCode()
    {
        // Arrange
        var message = "Resource not found";

        // Act
        var result = ApiResponseBuilder.NotFound<object>(message);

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
    public void NotFound_WithDefaultMessage_ShouldReturnDefaultMessage()
    {
        // Arrange & Act
        var result = ApiResponseBuilder.NotFound<string>();

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<string>;
        response!.Status.Message.Should().Be("Resource not found");
    }

    [Test]
    public void BadRequest_WithErrors_ShouldReturn400StatusCode()
    {
        // Arrange
        var errors = new List<string> { "Validation error 1", "Validation error 2" };
        var message = "Validation failed";

        // Act
        var result = ApiResponseBuilder.BadRequest<object>(errors, message);

        // Assert
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(400);
        
        var response = objectResult.Value as ApiResponse<object>;
        response!.Status.Code.Should().Be(400);
        response.Status.Message.Should().Be(message);
        response.Errors.Should().BeEquivalentTo(errors);
    }

    [Test]
    public void BadRequest_WithDefaultMessage_ShouldReturnDefaultMessage()
    {
        // Arrange
        var errors = new List<string> { "Error" };

        // Act
        var result = ApiResponseBuilder.BadRequest<object>(errors);

        // Assert
        var objectResult = result.Result as ObjectResult;
        var response = objectResult!.Value as ApiResponse<object>;
        response!.Status.Message.Should().Be("Bad request");
    }
}
