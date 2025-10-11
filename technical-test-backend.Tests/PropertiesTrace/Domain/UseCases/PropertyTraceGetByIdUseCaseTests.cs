using FluentAssertions;
using Module.PropertiesTrace;
using Moq;

namespace technical_test_backend.Tests.PropertiesTrace.Domain.UseCases;

[TestFixture]
public class PropertyTraceGetByIdUseCaseTests
{
    private Mock<PropertyTraceGateway> _propertyTraceGatewayMock = null!;
    private PropertyTraceGetByIdUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyTraceGatewayMock = new Mock<PropertyTraceGateway>();
        _useCase = new PropertyTraceGetByIdUseCase(_propertyTraceGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidId_ShouldReturnPropertyTrace()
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

        _propertyTraceGatewayMock.Setup(x => x.GetById(propertyTraceId)).ReturnsAsync(propertyTrace);

        // Act
        var result = await _useCase.Invoke(propertyTraceId);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be(propertyTraceId);
        result.Name.Should().Be("Armando Hernandez");
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);

        _propertyTraceGatewayMock.Verify(x => x.GetById(propertyTraceId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentId_ShouldReturnCorrectPropertyTrace()
    {
        // Arrange
        var propertyTraceId = "trace123";
        var propertyTrace = new PropertyTrace(
            propertyTraceId,
            new DateTime(2024, 5, 15),
            "John Doe",
            150000000m,
            1500m
        );

        _propertyTraceGatewayMock.Setup(x => x.GetById(propertyTraceId)).ReturnsAsync(propertyTrace);

        // Act
        var result = await _useCase.Invoke(propertyTraceId);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be(propertyTraceId);
        result.Name.Should().Be("John Doe");

        _propertyTraceGatewayMock.Verify(x => x.GetById(propertyTraceId), Times.Once);
    }
}
