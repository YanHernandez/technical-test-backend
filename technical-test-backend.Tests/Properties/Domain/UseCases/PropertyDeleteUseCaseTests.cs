using FluentAssertions;
using Module.Images;
using Module.Properties;
using Moq;

namespace technical_test_backend.Tests.Properties.Domain.UseCases;

[TestFixture]
public class PropertyDeleteUseCaseTests
{
    private Mock<PropertyGateway> _propertyGatewayMock = null!;
    private PropertyDeleteUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyGatewayMock = new Mock<PropertyGateway>();
        _useCase = new PropertyDeleteUseCase(_propertyGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidProperty_ShouldDeleteProperty()
    {
        // Arrange
        var createProperty = new CreateProperty
        {
            Name = "Test Property",
            Address = "123 Test St",
            Price = 100000,
            CodeInternal = "PROP001",
            Year = 2023,
            Owner = new CreateOwner
            {
                Name = "John Doe",
                Address = "456 Owner St",
                Birthday = new DateTime(1990, 1, 1),
            },
        };

        var propertyId = "507f1f77bcf86cd799439011";
        var savedProperty = new Property(
            propertyId,
            "Test Property",
            "123 Test St",
            100000,
            "PROP001",
            "Description 1",
            2023,
            200,
            new Owner(
                "owner123",
                "John Doe",
                "456 Owner St",
                new Image("img123", "photo.jpg", true),
                new DateTime(1990, 1, 1)
            ),
            new Image("img456", "property.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Delete(propertyId)).ReturnsAsync(savedProperty);

        // Act
        var result = await _useCase.Invoke(propertyId);

        // Assert
        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyId);
        result.Name.Should().Be("Test Property");
        result.Address.Should().Be("123 Test St");
        result.Price.Should().Be(100000);
        result.CodeInternal.Should().Be("PROP001");
        result.Year.Should().Be(2023);

        _propertyGatewayMock.Verify(x => x.Delete(propertyId), Times.Once);
    }
}
