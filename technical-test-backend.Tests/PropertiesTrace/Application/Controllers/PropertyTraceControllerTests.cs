using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Module.PropertiesTrace;
using Moq;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.PropertiesTrace.Application.Controllers;

[TestFixture]
public class PropertyTraceControllerTests
{
    private Mock<PropertyTraceGateway> _propertyTraceGatewayMock = null!;
    private Mock<PropertyTraceSaveUseCase> _propertyTraceSaveUseCaseMock = null!;
    private Mock<PropertyTraceGetByIdUseCase> _propertyTraceGetByIdUseCaseMock = null!;
    private Mock<PropertyTraceUpdateUseCase> _propertyTraceUpdateUseCaseMock = null!;
    private Mock<PropertyTraceDeleteUseCase> _propertyTraceDeleteUseCaseMock = null!;
    private Mock<IResponseService> _responseServiceMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private PropertyTraceController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyTraceGatewayMock = new Mock<PropertyTraceGateway>();
        _propertyTraceSaveUseCaseMock = new Mock<PropertyTraceSaveUseCase>(_propertyTraceGatewayMock.Object);
        _propertyTraceGetByIdUseCaseMock = new Mock<PropertyTraceGetByIdUseCase>(_propertyTraceGatewayMock.Object);
        _propertyTraceUpdateUseCaseMock = new Mock<PropertyTraceUpdateUseCase>(_propertyTraceGatewayMock.Object);
        _propertyTraceDeleteUseCaseMock = new Mock<PropertyTraceDeleteUseCase>(_propertyTraceGatewayMock.Object);
        _responseServiceMock = new Mock<IResponseService>();
        _mapperMock = new Mock<IMapper>();

        _controller = new PropertyTraceController(
            _propertyTraceSaveUseCaseMock.Object,
            _propertyTraceGetByIdUseCaseMock.Object,
            _propertyTraceUpdateUseCaseMock.Object,
            _propertyTraceDeleteUseCaseMock.Object,
            _responseServiceMock.Object,
            _mapperMock.Object
        );
    }

    [Test]
    public async Task Post_WithValidPropertyTrace_ShouldCreateAndReturnPropertyTrace()
    {
        // Arrange
        var createPropertyTraceDto = new CreatePropertyTraceDto
        {
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        var savedPropertyTrace = new PropertyTrace(
            "trace123",
            new DateTime(2025, 10, 9),
            "Armando Hernandez",
            250000000m,
            2500m
        );

        var propertyTraceDto = new PropertyTraceDto
        {
            IdPropertyTrace = "trace123",
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        var expectedResponse = new ActionResult<ApiResponse<PropertyTraceDto>>(
            new ObjectResult(new ApiResponse<PropertyTraceDto>()) { StatusCode = 201 }
        );

        _mapperMock.Setup(x => x.Map<CreatePropertyTrace>(createPropertyTraceDto)).Returns(createPropertyTrace);
        _propertyTraceSaveUseCaseMock.Setup(x => x.Invoke(createPropertyTrace)).ReturnsAsync(savedPropertyTrace);
        _mapperMock.Setup(x => x.Map<PropertyTraceDto>(savedPropertyTrace)).Returns(propertyTraceDto);
        _responseServiceMock
            .Setup(x => x.Created(propertyTraceDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.Post(createPropertyTraceDto);

        // Assert
        result.Should().NotBeNull();
        _mapperMock.Verify(x => x.Map<CreatePropertyTrace>(createPropertyTraceDto), Times.Once);
        _propertyTraceSaveUseCaseMock.Verify(x => x.Invoke(createPropertyTrace), Times.Once);
        _mapperMock.Verify(x => x.Map<PropertyTraceDto>(savedPropertyTrace), Times.Once);
        _responseServiceMock.Verify(x => x.Created(propertyTraceDto, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task Post_WithMinimalData_ShouldCreatePropertyTrace()
    {
        // Arrange
        var createPropertyTraceDto = new CreatePropertyTraceDto
        {
            Name = "Test",
            DateSale = DateTime.Now,
            Value = 0m,
            Tax = 0m,
            IdProperty = "prop1"
        };

        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Test",
            DateSale = DateTime.Now,
            Value = 0m,
            Tax = 0m,
            IdProperty = "prop1"
        };

        var savedPropertyTrace = new PropertyTrace("trace1", DateTime.Now, "Test", 0m, 0m);
        var propertyTraceDto = new PropertyTraceDto
        {
            IdPropertyTrace = "trace1",
            Name = "Test",
            DateSale = DateTime.Now,
            Value = 0m,
            Tax = 0m,
            IdProperty = "prop1"
        };

        var expectedResponse = new ActionResult<ApiResponse<PropertyTraceDto>>(
            new ObjectResult(new ApiResponse<PropertyTraceDto>()) { StatusCode = 201 }
        );

        _mapperMock.Setup(x => x.Map<CreatePropertyTrace>(createPropertyTraceDto)).Returns(createPropertyTrace);
        _propertyTraceSaveUseCaseMock.Setup(x => x.Invoke(createPropertyTrace)).ReturnsAsync(savedPropertyTrace);
        _mapperMock.Setup(x => x.Map<PropertyTraceDto>(savedPropertyTrace)).Returns(propertyTraceDto);
        _responseServiceMock.Setup(x => x.Created(propertyTraceDto, It.IsAny<string>())).Returns(expectedResponse);

        // Act
        var result = await _controller.Post(createPropertyTraceDto);

        // Assert
        result.Should().NotBeNull();
        _propertyTraceSaveUseCaseMock.Verify(x => x.Invoke(createPropertyTrace), Times.Once);
    }

    [Test]
    public async Task Put_WithValidIdAndData_ShouldUpdatePropertyTrace()
    {
        // Arrange
        var propertyTraceId = "507f1f77bcf86cd799439011";
        var updatePropertyTraceDto = new UpdatePropertyTraceDto
        {
            Name = "Updated Name",
            DateSale = new DateTime(2025, 12, 31),
            Value = 300000000m,
            Tax = 3000m,
            IdProperty = "ABC456"
        };

        var updatePropertyTrace = new UpdatePropertyTrace
        {
            Name = "Updated Name",
            DateSale = new DateTime(2025, 12, 31),
            Value = 300000000m,
            Tax = 3000m,
            IdProperty = "ABC456"
        };

        var existingPropertyTrace = new PropertyTrace(
            propertyTraceId,
            new DateTime(2025, 10, 9),
            "Old Name",
            250000000m,
            2500m
        );

        var expectedResponse = new OkObjectResult(
            new { status = new Status { Code = 200, Message = "PropertyTrace updated successfully" } }
        );

        _propertyTraceGetByIdUseCaseMock.Setup(x => x.Invoke(propertyTraceId)).ReturnsAsync(existingPropertyTrace);
        _mapperMock.Setup(x => x.Map<UpdatePropertyTrace>(updatePropertyTraceDto)).Returns(updatePropertyTrace);
        _propertyTraceUpdateUseCaseMock
            .Setup(x => x.Invoke(propertyTraceId, updatePropertyTrace))
            .Returns(Task.CompletedTask);
        _responseServiceMock.Setup(x => x.Ok(It.IsAny<string>())).Returns(expectedResponse);

        // Act
        var result = await _controller.Put(propertyTraceId, updatePropertyTraceDto);

        // Assert
        result.Should().NotBeNull();
        _propertyTraceGetByIdUseCaseMock.Verify(x => x.Invoke(propertyTraceId), Times.Once);
        _mapperMock.Verify(x => x.Map<UpdatePropertyTrace>(updatePropertyTraceDto), Times.Once);
        _propertyTraceUpdateUseCaseMock.Verify(x => x.Invoke(propertyTraceId, updatePropertyTrace), Times.Once);
        _responseServiceMock.Verify(x => x.Ok("PropertyTrace updated successfully"), Times.Once);
    }

    [Test]
    public async Task Put_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var propertyTraceId = "507f1f77bcf86cd799439011";
        var updatePropertyTraceDto = new UpdatePropertyTraceDto
        {
            Name = "Updated Name",
            DateSale = new DateTime(2025, 12, 31),
            Value = 300000000m,
            Tax = 3000m,
            IdProperty = "ABC456"
        };

        _propertyTraceGetByIdUseCaseMock
            .Setup(x => x.Invoke(propertyTraceId))
            .ThrowsAsync(new NotFoundException("Property trace", propertyTraceId));

        // Act
        Func<Task> act = async () => await _controller.Put(propertyTraceId, updatePropertyTraceDto);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
        _propertyTraceUpdateUseCaseMock.Verify(
            x => x.Invoke(It.IsAny<string>(), It.IsAny<UpdatePropertyTrace>()),
            Times.Never
        );
    }

    [Test]
    public async Task Delete_WithValidId_ShouldDeletePropertyTrace()
    {
        // Arrange
        var propertyTraceId = "507f1f77bcf86cd799439011";
        var propertyTrace = new PropertyTrace(
            propertyTraceId,
            new DateTime(2025, 10, 9),
            "Armando Hernandez",
            250000000m,
            2500m
        );

        var propertyTraceDto = new PropertyTraceDto
        {
            IdPropertyTrace = propertyTraceId,
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        var expectedResponse = new ActionResult<ApiResponse<PropertyTraceDto>>(
            new OkObjectResult(new ApiResponse<PropertyTraceDto>())
        );

        _propertyTraceGetByIdUseCaseMock.Setup(x => x.Invoke(propertyTraceId)).ReturnsAsync(propertyTrace);
        _propertyTraceDeleteUseCaseMock.Setup(x => x.Invoke(propertyTraceId)).ReturnsAsync(propertyTrace);
        _mapperMock.Setup(x => x.Map<PropertyTraceDto>(propertyTrace)).Returns(propertyTraceDto);
        _responseServiceMock
            .Setup(x => x.Ok(propertyTraceDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.Delete(propertyTraceId);

        // Assert
        result.Should().NotBeNull();
        _propertyTraceGetByIdUseCaseMock.Verify(x => x.Invoke(propertyTraceId), Times.Once);
        _propertyTraceDeleteUseCaseMock.Verify(x => x.Invoke(propertyTraceId), Times.Once);
        _mapperMock.Verify(x => x.Map<PropertyTraceDto>(propertyTrace), Times.Once);
        _responseServiceMock.Verify(x => x.Ok(propertyTraceDto, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task Delete_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var propertyTraceId = "507f1f77bcf86cd799439011";

        _propertyTraceGetByIdUseCaseMock
            .Setup(x => x.Invoke(propertyTraceId))
            .ThrowsAsync(new NotFoundException("Property trace", propertyTraceId));

        // Act
        Func<Task> act = async () => await _controller.Delete(propertyTraceId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
        _propertyTraceDeleteUseCaseMock.Verify(x => x.Invoke(It.IsAny<string>()), Times.Never);
    }
}
