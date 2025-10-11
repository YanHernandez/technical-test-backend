using FluentAssertions;
using Module.PropertiesTrace;
using Moq;

namespace technical_test_backend.Tests.PropertiesTrace.Domain.UseCases;

[TestFixture]
public class PropertyTraceUpdateUseCaseTests
{
    private Mock<PropertyTraceGateway> _propertyTraceGatewayMock = null!;
    private PropertyTraceUpdateUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyTraceGatewayMock = new Mock<PropertyTraceGateway>();
        _useCase = new PropertyTraceUpdateUseCase(_propertyTraceGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidIdAndData_ShouldUpdatePropertyTrace()
    {
        // Arrange
        var propertyTraceId = "507f1f77bcf86cd799439011";
        var updatePropertyTrace = new UpdatePropertyTrace
        {
            Name = "Updated Name",
            DateSale = new DateTime(2025, 12, 31),
            Value = 300000000m,
            Tax = 3000m,
            IdProperty = "ABC456"
        };

        _propertyTraceGatewayMock
            .Setup(x => x.Update(propertyTraceId, updatePropertyTrace))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyTraceId, updatePropertyTrace);

        // Assert
        _propertyTraceGatewayMock.Verify(x => x.Update(propertyTraceId, updatePropertyTrace), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentData_ShouldUpdatePropertyTrace()
    {
        // Arrange
        var propertyTraceId = "trace123";
        var updatePropertyTrace = new UpdatePropertyTrace
        {
            Name = "Another Name",
            DateSale = new DateTime(2024, 1, 1),
            Value = 100000m,
            Tax = 100m,
            IdProperty = "prop456"
        };

        _propertyTraceGatewayMock
            .Setup(x => x.Update(propertyTraceId, updatePropertyTrace))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyTraceId, updatePropertyTrace);

        // Assert
        _propertyTraceGatewayMock.Verify(x => x.Update(propertyTraceId, updatePropertyTrace), Times.Once);
    }
}
