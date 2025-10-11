using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Module.Images;
using Module.Properties;
using Module.PropertiesTrace;
using Moq;
using technical_test_backend.Common;
using technical_test_backend.Controllers;

namespace technical_test_backend.Tests.Properties.Application.Controllers;

[TestFixture]
public class PropertyControllerTests
{
    private Mock<PropertyGateway> _propertyGatewayMock = null!;
    private Mock<PropertySaveUseCase> _propertySaveUseCaseMock = null!;
    private Mock<PropertyGetAllUseCase> _propertyGetAllUseCaseMock = null!;
    private Mock<PropertyGetUseCase> _propertyGetUseCaseMock = null!;
    private Mock<PropertyUpdateUseCase> _propertyUpdateUseCaseMock = null!;
    private Mock<PropertyDeleteUseCase> _propertyDeleteUseCaseMock = null!;
    private Mock<IResponseService> _responseServiceMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private PropertyController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyGatewayMock = new Mock<PropertyGateway>();
        _propertySaveUseCaseMock = new Mock<PropertySaveUseCase>(_propertyGatewayMock.Object);
        _propertyGetAllUseCaseMock = new Mock<PropertyGetAllUseCase>(_propertyGatewayMock.Object);
        _propertyGetUseCaseMock = new Mock<PropertyGetUseCase>(_propertyGatewayMock.Object);
        _propertyUpdateUseCaseMock = new Mock<PropertyUpdateUseCase>(_propertyGatewayMock.Object);
        _propertyDeleteUseCaseMock = new Mock<PropertyDeleteUseCase>(_propertyGatewayMock.Object);
        _responseServiceMock = new Mock<IResponseService>();
        _mapperMock = new Mock<IMapper>();

        _controller = new PropertyController(
            _propertySaveUseCaseMock.Object,
            _propertyGetUseCaseMock.Object,
            _propertyGetAllUseCaseMock.Object,
            _propertyUpdateUseCaseMock.Object,
            _propertyDeleteUseCaseMock.Object,
            _responseServiceMock.Object,
            _mapperMock.Object
        );
    }

    [Test]
    public async Task GetAll_WithValidFilter_ShouldReturnPaginatedProperties()
    {
        // Arrange
        var filterDto = new PropertyFilterDto
        {
            Name = "Test",
            MinPrice = 50000,
            MaxPrice = 150000,
            PageNumber = 1,
            PageSize = 10,
        };

        var filter = new PropertyFilter()
        {
            Name = "Test",
            Address = null,
            MinPrice = 50000,
            MaxPrice = 150000,
            PageNumber = 1,
            PageSize = 10,
        };
        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Test Property",
                "Address",
                100000,
                "CODE",
                "Description",
                2023,
                200,
                new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
                new Image("i2", "p.jpg", true)
            ),
        };
        var paginatedResponse = new PaginatedResponse<Property>(properties, 1, 1, 10);
        var propertyDto = new PropertyDto
        {
            IdProperty = "id1",
            Name = "Test Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            ImageUrl = "https://bucket.com/property.jpg",
        };
        var paginatedResponseDto = new PaginatedResponse<PropertyDto>(
            new List<PropertyDto> { propertyDto },
            1,
            1,
            10
        );
        var expectedResponse = new ActionResult<ApiResponse<PaginatedResponse<PropertyDto>>>(
            new OkObjectResult(new ApiResponse<PaginatedResponse<PropertyDto>>())
        );

        _mapperMock.Setup(x => x.Map<PropertyFilter>(filterDto)).Returns(filter);
        _propertyGetAllUseCaseMock.Setup(x => x.Invoke(filter)).ReturnsAsync(paginatedResponse);
        _mapperMock.Setup(x => x.Map<PropertyDto>(It.IsAny<Property>())).Returns(propertyDto);
        _responseServiceMock
            .Setup(x => x.Ok(It.IsAny<PaginatedResponse<PropertyDto>>(), It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.GetAll(filterDto);

        // Assert
        result.Should().NotBeNull();
        _mapperMock.Verify(x => x.Map<PropertyFilter>(filterDto), Times.Once);
        _propertyGetAllUseCaseMock.Verify(x => x.Invoke(filter), Times.Once);
        _mapperMock.Verify(x => x.Map<PropertyDto>(It.IsAny<Property>()), Times.Once);
        _responseServiceMock.Verify(
            x => x.Ok(It.IsAny<PaginatedResponse<PropertyDto>>(), It.IsAny<string>()),
            Times.Once
        );
    }

    [Test]
    public async Task GetById_WithValidId_ShouldReturnProperty()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var property = new Property(
            propertyId,
            "Property",
            "Address",
            100000,
            "CODE",
            "Description",
            2023,
            200,
            new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
            new Image("i2", "p.jpg", true)
        );
        var propertyDto = new PropertyDto()
        {
            IdProperty = propertyId,
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            ImageUrl = "https://bucket.com/property.jpg",
        };
        var expectedResponse = new ActionResult<ApiResponse<PropertyDto>>(
            new OkObjectResult(new ApiResponse<PropertyDto>())
        );

        _propertyGetUseCaseMock.Setup(x => x.Invoke(propertyId)).ReturnsAsync(property);
        _mapperMock.Setup(x => x.Map<PropertyDto>(property)).Returns(propertyDto);
        _responseServiceMock
            .Setup(x => x.Ok(propertyDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.GetById(propertyId);

        // Assert
        result.Should().NotBeNull();
        _propertyGetUseCaseMock.Verify(x => x.Invoke(propertyId), Times.Once);
        _mapperMock.Verify(x => x.Map<PropertyDto>(property), Times.Once);
        _responseServiceMock.Verify(x => x.Ok(propertyDto, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task Post_WithValidProperty_ShouldCreateAndReturnProperty()
    {
        // Arrange
        var createPropertyDto = new CreatePropertyDto
        {
            Name = "New Property",
            Address = "New Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            Owner = new CreateOwnerDto { Name = "Owner", Birthday = DateTime.Now },
        };

        var createProperty = new CreateProperty
        {
            Name = "New Property",
            Address = "New Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            Description = "Description",
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now,
            },
        };

        var savedProperty = new Property(
            "id1",
            "New Property",
            "New Address",
            100000,
            "CODE",
            "Description",
            2023,
            200,
            new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
            new Image("i2", "p.jpg", true)
        );

        var propertyDto = new PropertyDto
        {
            IdProperty = "id1",
            Name = "New Property",
            Address = "New Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            ImageUrl = "https://bucket.com/property.jpg",
        };

        var expectedResponse = new ActionResult<ApiResponse<PropertyDto>>(
            new ObjectResult(new ApiResponse<PropertyDto>()) { StatusCode = 201 }
        );

        _mapperMock.Setup(x => x.Map<CreateProperty>(createPropertyDto)).Returns(createProperty);
        _propertySaveUseCaseMock.Setup(x => x.Invoke(createProperty)).ReturnsAsync(savedProperty);
        _mapperMock.Setup(x => x.Map<PropertyDto>(savedProperty)).Returns(propertyDto);
        _responseServiceMock
            .Setup(x => x.Created(propertyDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.Post(createPropertyDto);

        // Assert
        result.Should().NotBeNull();
        _mapperMock.Verify(x => x.Map<CreateProperty>(createPropertyDto), Times.Once);
        _propertySaveUseCaseMock.Verify(x => x.Invoke(createProperty), Times.Once);
        _mapperMock.Verify(x => x.Map<PropertyDto>(savedProperty), Times.Once);
        _responseServiceMock.Verify(x => x.Created(propertyDto, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task Put_WithValidIdAndData_ShouldUpdateProperty()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updatePropertyDto = new UpdatePropertyDto
        {
            Name = "Updated Property",
            Address = "Updated Address",
            Price = 150000,
            CodeInternal = "UPDATED",
            Year = 2024,
            Description = "Description",
        };

        var updateProperty = new UpdateProperty
        {
            Name = "Updated Property",
            Address = "Updated Address",
            Price = 150000,
            CodeInternal = "UPDATED",
            Year = 2024,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now,
            },
        };

        var existingProperty = new Property(
            propertyId,
            "Property",
            "Address",
            100000,
            "CODE",
            "Description",
            2023,
            200,
            new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
            new Image("i2", "p.jpg", true)
        );

        var expectedResponse = new OkObjectResult(
            new { status = new Status { Code = 200, Message = "Property updated successfully" } }
        );

        _propertyGetUseCaseMock.Setup(x => x.Invoke(propertyId)).ReturnsAsync(existingProperty);
        _mapperMock.Setup(x => x.Map<UpdateProperty>(updatePropertyDto)).Returns(updateProperty);
        _propertyUpdateUseCaseMock
            .Setup(x => x.Invoke(propertyId, updateProperty))
            .Returns(Task.CompletedTask);
        _responseServiceMock.Setup(x => x.Ok(It.IsAny<string>())).Returns(expectedResponse);

        // Act
        var result = await _controller.Put(propertyId, updatePropertyDto);

        // Assert
        result.Should().NotBeNull();
        _propertyGetUseCaseMock.Verify(x => x.Invoke(propertyId), Times.Once);
        _mapperMock.Verify(x => x.Map<UpdateProperty>(updatePropertyDto), Times.Once);
        _propertyUpdateUseCaseMock.Verify(x => x.Invoke(propertyId, updateProperty), Times.Once);
        _responseServiceMock.Verify(x => x.Ok("Property updated successfully"), Times.Once);
    }

    [Test]
    public void Put_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updatePropertyDto = new UpdatePropertyDto
        {
            Name = "Updated Property",
            Address = "Updated Address",
            Price = 150000,
            CodeInternal = "UPDATED",
            Year = 2024,
            Description = "Description",
        };

        _propertyGetUseCaseMock.Setup(x => x.Invoke(propertyId)).ReturnsAsync((Property)null!);

        // Act
        Func<Task> act = async () => await _controller.Put(propertyId, updatePropertyDto);

        // Assert
        act.Should()
            .ThrowAsync<NotFoundException>()
            .WithMessage($"Property with id {propertyId} was not found.");
        _propertyUpdateUseCaseMock.Verify(
            x => x.Invoke(It.IsAny<string>(), It.IsAny<UpdateProperty>()),
            Times.Never
        );
    }

    [Test]
    public async Task Delete_WithValidId_ShouldDeleteProperty()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var property = new Property(
            propertyId,
            "Property",
            "Address",
            100000,
            "CODE",
            "Description",
            2023,
            200,
            new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
            new Image("i2", "p.jpg", true)
        );

        var propertyDto = new PropertyDto()
        {
            IdProperty = propertyId,
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            ImageUrl = "https://bucket.com/property.jpg",
        };

        var expectedResponse = new ActionResult<ApiResponse<PropertyDto>>(
            new OkObjectResult(new ApiResponse<PropertyDto>())
        );

        _propertyGetUseCaseMock.Setup(x => x.Invoke(propertyId)).ReturnsAsync(property);
        _propertyDeleteUseCaseMock.Setup(x => x.Invoke(propertyId)).ReturnsAsync(property);
        _mapperMock.Setup(x => x.Map<PropertyDto>(property)).Returns(propertyDto);
        _responseServiceMock
            .Setup(x => x.Ok(propertyDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.Delete(propertyId);

        // Assert
        result.Should().NotBeNull();
        _propertyGetUseCaseMock.Verify(x => x.Invoke(propertyId), Times.Once);
        _propertyDeleteUseCaseMock.Verify(x => x.Invoke(propertyId), Times.Once);
        _mapperMock.Verify(x => x.Map<PropertyDto>(property), Times.Once);
        _responseServiceMock.Verify(x => x.Ok(propertyDto, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void Delete_WithNonExistentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";

        _propertyGetUseCaseMock.Setup(x => x.Invoke(propertyId)).ReturnsAsync((Property)null!);

        // Act
        Func<Task> act = async () => await _controller.Delete(propertyId);

        // Assert
        act.Should()
            .ThrowAsync<NotFoundException>()
            .WithMessage($"Property with id {propertyId} was not found.");
        _propertyDeleteUseCaseMock.Verify(x => x.Invoke(It.IsAny<string>()), Times.Never);
    }
}
