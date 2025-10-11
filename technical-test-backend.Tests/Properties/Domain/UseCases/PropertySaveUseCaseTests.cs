using FluentAssertions;
using Module.Images;
using Module.Properties;
using Moq;

namespace technical_test_backend.Tests.Properties.Domain.UseCases;

[TestFixture]
public class PropertySaveUseCaseTests
{
    private Mock<PropertyGateway> _propertyGatewayMock = null!;
    private PropertySaveUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyGatewayMock = new Mock<PropertyGateway>();
        _useCase = new PropertySaveUseCase(_propertyGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidProperty_ShouldSaveAndReturnProperty()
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

        _propertyGatewayMock.Setup(x => x.Save(createProperty)).ReturnsAsync(propertyId);
        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(savedProperty);

        // Act
        var result = await _useCase.Invoke(createProperty);

        // Assert
        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyId);
        result.Name.Should().Be("Test Property");
        result.Address.Should().Be("123 Test St");
        result.Price.Should().Be(100000);
        result.CodeInternal.Should().Be("PROP001");
        result.Year.Should().Be(2023);

        _propertyGatewayMock.Verify(x => x.Save(createProperty), Times.Once);
        _propertyGatewayMock.Verify(x => x.Get(propertyId), Times.Once);
    }

    [Test]
    public async Task Invoke_ShouldCallGatewayInCorrectOrder()
    {
        // Arrange
        var createProperty = new CreateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 50000,
            CodeInternal = "CODE",
            Year = 2020,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now,
            },
        };

        var propertyId = "507f1f77bcf86cd799439011";
        var property = new Property(
            propertyId,
            "Property",
            "Address",
            50000,
            "CODE",
            "Description 1",
            2020,
            200,
            new Owner("o1", "Owner", "Owner Address", new Image("i1", "o.jpg", true), DateTime.Now),
            new Image("i2", "p.jpg", true)
        );

        var callOrder = new List<string>();
        _propertyGatewayMock
            .Setup(x => x.Save(It.IsAny<CreateProperty>()))
            .ReturnsAsync(propertyId)
            .Callback(() => callOrder.Add("Save"));
        _propertyGatewayMock
            .Setup(x => x.Get(It.IsAny<string>()))
            .ReturnsAsync(property)
            .Callback(() => callOrder.Add("Get"));

        // Act
        await _useCase.Invoke(createProperty);

        // Assert
        callOrder.Should().HaveCount(2);
        callOrder[0].Should().Be("Save");
        callOrder[1].Should().Be("Get");
    }

    [Test]
    public async Task Invoke_WithDifferentPropertyData_ShouldReturnCorrectProperty()
    {
        // Arrange
        var createProperty = new CreateProperty
        {
            Name = "Luxury Villa",
            Address = "789 Beach Rd",
            Price = 500000,
            CodeInternal = "LUX001",
            Year = 2024,
            Owner = new CreateOwner
            {
                Name = "Jane Smith",
                Address = "321 Owner Ave",
                Birthday = new DateTime(1985, 5, 15),
            },
        };

        var propertyId = "507f1f77bcf86cd799439012";
        var savedProperty = new Property(
            propertyId,
            "Luxury Villa",
            "789 Beach Rd",
            500000,
            "LUX001",
            "Description 1",
            2024,
            200,
            new Owner(
                "owner456",
                "Jane Smith",
                "321 Owner Ave",
                new Image("img789", "jane.jpg", true),
                new DateTime(1985, 5, 15)
            ),
            new Image("img101", "villa.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Save(createProperty)).ReturnsAsync(propertyId);
        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(savedProperty);

        // Act
        var result = await _useCase.Invoke(createProperty);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Luxury Villa");
        result.Price.Should().Be(500000);
        result.Owner.Name.Should().Be("Jane Smith");
    }
}
