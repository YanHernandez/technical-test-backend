using FluentAssertions;
using Module.Properties;
using Module.PropertiesTrace;
using Moq;

namespace technical_test_backend.Tests.PropertiesTrace.Domain.UseCases;

[TestFixture]
public class PropertyTraceSaveUseCaseTests
{
    private Mock<PropertyTraceGateway> _propertyTraceGatewayMock = null!;
    private PropertyTraceSaveUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyTraceGatewayMock = new Mock<PropertyTraceGateway>();
        _useCase = new PropertyTraceSaveUseCase(_propertyTraceGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidPropertyTrace_ShouldSaveAndReturnPropertyTrace()
    {
        // Arrange
        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        var propertyTraceId = "507f1f77bcf86cd799439011";
        var savedPropertyTrace = new PropertyTrace(
            propertyTraceId,
            new DateTime(2025, 10, 9),
            "Armando Hernandez",
            250000000m,
            2500m
        );

        _propertyTraceGatewayMock.Setup(x => x.Save(createPropertyTrace)).ReturnsAsync(propertyTraceId);
        _propertyTraceGatewayMock.Setup(x => x.GetById(propertyTraceId)).ReturnsAsync(savedPropertyTrace);

        // Act
        var result = await _useCase.Invoke(createPropertyTrace);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be(propertyTraceId);
        result.Name.Should().Be("Armando Hernandez");
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);

        _propertyTraceGatewayMock.Verify(x => x.Save(createPropertyTrace), Times.Once);
        _propertyTraceGatewayMock.Verify(x => x.GetById(propertyTraceId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithMinimalData_ShouldSaveAndReturnPropertyTrace()
    {
        // Arrange
        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Test",
            DateSale = DateTime.Now,
            Value = 0m,
            Tax = 0m,
            IdProperty = "prop1"
        };

        var propertyTraceId = "trace1";
        var savedPropertyTrace = new PropertyTrace(
            propertyTraceId,
            DateTime.Now,
            "Test",
            0m,
            0m
        );

        _propertyTraceGatewayMock.Setup(x => x.Save(createPropertyTrace)).ReturnsAsync(propertyTraceId);
        _propertyTraceGatewayMock.Setup(x => x.GetById(propertyTraceId)).ReturnsAsync(savedPropertyTrace);

        // Act
        var result = await _useCase.Invoke(createPropertyTrace);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be(propertyTraceId);

        _propertyTraceGatewayMock.Verify(x => x.Save(createPropertyTrace), Times.Once);
        _propertyTraceGatewayMock.Verify(x => x.GetById(propertyTraceId), Times.Once);
    }
}
