using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Module.Seeds;
using Moq;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Seeds.Application.Controllers;

[TestFixture]
public class SeedControllerTests
{
    private Mock<SeedGateway> _seedGatewayMock = null!;
    private Mock<SeedGenerateUseCase> _seedGenerateUseCaseMock = null!;
    private Mock<IResponseService> _responseServiceMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private SeedController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _seedGatewayMock = new Mock<SeedGateway>();
        _seedGenerateUseCaseMock = new Mock<SeedGenerateUseCase>(_seedGatewayMock.Object);
        _responseServiceMock = new Mock<IResponseService>();
        _mapperMock = new Mock<IMapper>();

        _controller = new SeedController(
            _seedGenerateUseCaseMock.Object,
            _responseServiceMock.Object,
            _mapperMock.Object
        );
    }

    [Test]
    public async Task GenerateProperties_WithValidRequest_ShouldGenerateProperties()
    {
        // Arrange
        var requestDto = new SeedRequestDto { Count = 50 };
        var request = new SeedRequest { Count = 50 };
        var response = new SeedResponse
        {
            PropertiesCreated = 50,
            Message = "Successfully created 50 properties"
        };
        var responseDto = new SeedResponseDto
        {
            PropertiesCreated = 50,
            Message = "Successfully created 50 properties"
        };
        var expectedResponse = new ActionResult<ApiResponse<SeedResponseDto>>(
            new ObjectResult(new ApiResponse<SeedResponseDto>()) { StatusCode = 201 }
        );

        _mapperMock.Setup(x => x.Map<SeedRequest>(requestDto)).Returns(request);
        _seedGenerateUseCaseMock.Setup(x => x.Invoke(request)).ReturnsAsync(response);
        _mapperMock.Setup(x => x.Map<SeedResponseDto>(response)).Returns(responseDto);
        _responseServiceMock
            .Setup(x => x.Created(responseDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.GenerateProperties(requestDto);

        // Assert
        result.Should().NotBeNull();
        _mapperMock.Verify(x => x.Map<SeedRequest>(requestDto), Times.Once);
        _seedGenerateUseCaseMock.Verify(x => x.Invoke(request), Times.Once);
        _mapperMock.Verify(x => x.Map<SeedResponseDto>(response), Times.Once);
        _responseServiceMock.Verify(x => x.Created(responseDto, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task GenerateProperties_WithNullRequest_ShouldUseDefaultCount()
    {
        // Arrange
        var defaultRequest = new SeedRequest { Count = 30 };
        var response = new SeedResponse
        {
            PropertiesCreated = 30,
            Message = "Successfully created 30 properties"
        };
        var responseDto = new SeedResponseDto
        {
            PropertiesCreated = 30,
            Message = "Successfully created 30 properties"
        };
        var expectedResponse = new ActionResult<ApiResponse<SeedResponseDto>>(
            new ObjectResult(new ApiResponse<SeedResponseDto>()) { StatusCode = 201 }
        );

        _seedGenerateUseCaseMock
            .Setup(x => x.Invoke(It.Is<SeedRequest>(r => r.Count == 30)))
            .ReturnsAsync(response);
        _mapperMock.Setup(x => x.Map<SeedResponseDto>(response)).Returns(responseDto);
        _responseServiceMock
            .Setup(x => x.Created(responseDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.GenerateProperties(null);

        // Assert
        result.Should().NotBeNull();
        _seedGenerateUseCaseMock.Verify(
            x => x.Invoke(It.Is<SeedRequest>(r => r.Count == 30)),
            Times.Once
        );
        _mapperMock.Verify(x => x.Map<SeedRequest>(It.IsAny<SeedRequestDto>()), Times.Never);
        _mapperMock.Verify(x => x.Map<SeedResponseDto>(response), Times.Once);
    }

    [Test]
    public async Task GenerateProperties_WithCustomCount_ShouldGenerateCustomNumber()
    {
        // Arrange
        var requestDto = new SeedRequestDto { Count = 100 };
        var request = new SeedRequest { Count = 100 };
        var response = new SeedResponse
        {
            PropertiesCreated = 100,
            Message = "Successfully created 100 properties"
        };
        var responseDto = new SeedResponseDto
        {
            PropertiesCreated = 100,
            Message = "Successfully created 100 properties"
        };
        var expectedResponse = new ActionResult<ApiResponse<SeedResponseDto>>(
            new ObjectResult(new ApiResponse<SeedResponseDto>()) { StatusCode = 201 }
        );

        _mapperMock.Setup(x => x.Map<SeedRequest>(requestDto)).Returns(request);
        _seedGenerateUseCaseMock.Setup(x => x.Invoke(request)).ReturnsAsync(response);
        _mapperMock.Setup(x => x.Map<SeedResponseDto>(response)).Returns(responseDto);
        _responseServiceMock
            .Setup(x => x.Created(responseDto, It.IsAny<string>()))
            .Returns(expectedResponse);

        // Act
        var result = await _controller.GenerateProperties(requestDto);

        // Assert
        result.Should().NotBeNull();
        _seedGenerateUseCaseMock.Verify(x => x.Invoke(request), Times.Once);
    }
}
