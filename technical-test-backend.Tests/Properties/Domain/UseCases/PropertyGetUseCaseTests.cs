using FluentAssertions;
using Module.Images;
using Module.Properties;
using Moq;

namespace technical_test_backend.Tests.Properties.Domain.UseCases;

[TestFixture]
public class PropertyGetUseCaseTests
{
    private Mock<PropertyGateway> _propertyGatewayMock = null!;
    private PropertyGetUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyGatewayMock = new Mock<PropertyGateway>();
        _useCase = new PropertyGetUseCase(_propertyGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidId_ShouldReturnProperty()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var expectedProperty = new Property(
            propertyId,
            "Test Property",
            "123 Test St",
            100000,
            "PROP001",
            "Test Description",
            2023,
            200,
            new Owner(
                "owner123",
                "John Doe",
                "456 Owner St",
                new Image("img123", "owner.jpg", true),
                new DateTime(1990, 1, 1)
            ),
            new Image("img456", "property.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(expectedProperty);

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

        _propertyGatewayMock.Verify(x => x.Get(propertyId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentId_ShouldCallGatewayWithCorrectId()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439012";
        var property = new Property(
            propertyId,
            "Another Property",
            "456 Other St",
            200000,
            "PROP002",
            "Test Description",
            2024,
            200,
            new Owner(
                "owner456",
                "Jane Smith",
                "789 Owner Ave",
                new Image("img789", "jane.jpg", true),
                new DateTime(1985, 5, 15)
            ),
            new Image("img101", "prop2.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(property);

        // Act
        var result = await _useCase.Invoke(propertyId);

        // Assert
        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyId);
        _propertyGatewayMock.Verify(x => x.Get(propertyId), Times.Once);
    }

    [Test]
    public async Task Invoke_ShouldReturnPropertyWithOwnerDetails()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var ownerBirthday = new DateTime(1990, 1, 1);
        var property = new Property(
            propertyId,
            "Property",
            "Address",
            100000,
            "Test Description",
            "PROP001",
            2023,
            200,
            new Owner(
                "owner123",
                "John Doe",
                "Owner Address",
                new Image("img123", "owner.jpg", true),
                ownerBirthday
            ),
            new Image("img456", "property.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(property);

        // Act
        var result = await _useCase.Invoke(propertyId);

        // Assert
        result.Owner.Should().NotBeNull();
        result.Owner.IdOwner.Should().Be("owner123");
        result.Owner.Name.Should().Be("John Doe");
        result.Owner.Address.Should().Be("Owner Address");
        result.Owner.Birthday.Should().Be(ownerBirthday);
    }

    [Test]
    public async Task Invoke_ShouldReturnPropertyWithImageDetails()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var property = new Property(
            propertyId,
            "Property",
            "Address",
            100000,
            "Test Description",
            "PROP001",
            2023,
            200,
            new Owner(
                "owner123",
                "Owner",
                "Owner Address",
                new Image("img123", "owner.jpg", true),
                DateTime.Now
            ),
            new Image("img456", "property.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(property);

        // Act
        var result = await _useCase.Invoke(propertyId);

        // Assert
        result.Image.Should().NotBeNull();
        result.Image.IdImage.Should().Be("img456");
        result.Image.File.Should().Be("property.jpg");
        result.Image.Enabled.Should().Be(true);
    }

    [Test]
    public async Task Invoke_MultipleCallsWithSameId_ShouldReturnSameProperty()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var property = new Property(
            propertyId,
            "Property",
            "Address",
            100000,
            "Test Description",
            "PROP001",
            2023,
            200,
            new Owner(
                "owner123",
                "Owner",
                "Owner Address",
                new Image("img123", "owner.jpg", true),
                DateTime.Now
            ),
            new Image("img456", "property.jpg", true)
        );

        _propertyGatewayMock.Setup(x => x.Get(propertyId)).ReturnsAsync(property);

        // Act
        var result1 = await _useCase.Invoke(propertyId);
        var result2 = await _useCase.Invoke(propertyId);

        // Assert
        result1.IdProperty.Should().Be(result2.IdProperty);
        result1.Name.Should().Be(result2.Name);
        _propertyGatewayMock.Verify(x => x.Get(propertyId), Times.Exactly(2));
    }
}
