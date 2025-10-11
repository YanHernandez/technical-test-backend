using FluentAssertions;
using Module.Images;
using Module.Properties;

namespace technical_test_backend.Tests.Properties.Domain.Entities;

[TestFixture]
public class PropertyTests
{
    [Test]
    public void Constructor_WithValidParameters_ShouldCreateProperty()
    {
        // Arrange
        var idProperty = "507f1f77bcf86cd799439011";
        var name = "Beautiful House";
        var address = "123 Main St";
        var price = 250000m;
        var description = "Description 1";
        var codeInternal = "PROP001";
        var year = 2020;
        var sqFt = 200;
        var owner = new Owner(
            "owner1",
            "John Doe",
            "456 Oak Ave",
            new Image("img1", "/images/owner.jpg", true),
            DateTime.Now
        );
        var image = new Image("img2", "/images/house.jpg", true);

        // Act
        var property = new Property(
            idProperty,
            name,
            address,
            price,
            codeInternal,
            description,
            year,
            sqFt,
            owner,
            image
        );

        // Assert
        property.Should().NotBeNull();
        property.IdProperty.Should().Be(idProperty);
        property.Name.Should().Be(name);
        property.Address.Should().Be(address);
        property.Price.Should().Be(price);
        property.CodeInternal.Should().Be(codeInternal);
        property.Year.Should().Be(year);
        property.Owner.Should().Be(owner);
        property.Image.Should().Be(image);
    }

    [Test]
    public void Constructor_WithDifferentData_ShouldCreateProperty()
    {
        // Arrange
        var idProperty = "507f1f77bcf86cd799439012";
        var name = "Modern Apartment";
        var address = "789 Elm St";
        var price = 180000m;
        var description = "Description 2";
        var codeInternal = "PROP002";
        var year = 2022;
        var sqFt = 150;
        var owner = new Owner(
            "owner2",
            "Jane Smith",
            "321 Pine St",
            new Image("img3", "/images/jane.jpg", true),
            DateTime.Now
        );
        var image = new Image("img4", "/images/apartment.jpg", true);

        // Act
        var property = new Property(
            idProperty,
            name,
            address,
            price,
            codeInternal,
            description,
            year,
            sqFt,
            owner,
            image
        );

        // Assert
        property.Should().NotBeNull();
        property.IdProperty.Should().Be(idProperty);
        property.Name.Should().Be(name);
        property.Price.Should().Be(price);
        property.Description.Should().Be(description);
        property.Year.Should().Be(year);
        property.SqFt.Should().Be(sqFt);
    }

    [Test]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var property = new Property(
            "id1",
            "House",
            "Address 1",
            100000m,
            "CODE1",
            "Description 1",
            2020,
            200,
            new Owner(
                "owner1",
                "Owner 1",
                "Owner Address",
                new Image("img1", "owner.jpg", true),
                DateTime.Now
            ),
            new Image("img2", "house.jpg", true)
        );

        var newName = "Updated House";
        var newPrice = 150000m;

        // Act
        property.Name = newName;
        property.Price = newPrice;

        // Assert
        property.Name.Should().Be(newName);
        property.Price.Should().Be(newPrice);
    }

    [Test]
    public void Constructor_WithMinimumPrice_ShouldCreateProperty()
    {
        // Arrange
        var price = 0m;
        var owner = new Owner(
            "owner1",
            "Owner",
            "Address",
            new Image("img1", "owner.jpg", true),
            DateTime.Now
        );
        var image = new Image("img2", "property.jpg", true);

        // Act
        var property = new Property(
            "id1",
            "Cheap Property",
            "Address",
            price,
            "CODE1",
            "Description 1",
            2020,
            200,
            owner,
            image
        );

        // Assert
        property.Should().NotBeNull();
        property.Price.Should().Be(0m);
    }

    [Test]
    public void Constructor_WithHighPrice_ShouldCreateProperty()
    {
        // Arrange
        var price = 10000000m;
        var owner = new Owner(
            "owner1",
            "Owner",
            "Address",
            new Image("img1", "owner.jpg", true),
            DateTime.Now
        );
        var image = new Image("img2", "luxury.jpg", true);

        // Act
        var property = new Property(
            "id1",
            "Luxury Villa",
            "Address",
            price,
            "CODE1",
            "Description 1",
            2023,
            200,
            owner,
            image
        );

        // Assert
        property.Should().NotBeNull();
        property.Price.Should().Be(10000000m);
    }

    [Test]
    public void Constructor_WithOldYear_ShouldCreateProperty()
    {
        // Arrange
        var year = 1950;
        var owner = new Owner(
            "owner1",
            "Owner",
            "Address",
            new Image("img1", "owner.jpg", true),
            DateTime.Now
        );
        var image = new Image("img2", "old-house.jpg", true);

        // Act
        var property = new Property(
            "id1",
            "Historic House",
            "Address",
            100000m,
            "CODE1",
            "Description 1",
            year,
            200,
            owner,
            image
        );

        // Assert
        property.Should().NotBeNull();
        property.Year.Should().Be(1950);
    }
}
