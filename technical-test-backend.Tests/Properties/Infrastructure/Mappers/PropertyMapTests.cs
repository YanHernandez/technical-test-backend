using FluentAssertions;
using Module.Images;
using Module.Properties;

namespace technical_test_backend.Tests.Properties.Infrastructure.Mappers;

[TestFixture]
public class PropertyMapTests
{
    [Test]
    public void ToModel_WithValidProperty_ShouldReturnPropertyModel()
    {
        // Arrange
        var photo = new Image("img1", "/images/owner.jpg", true);
        var owner = new Owner("owner1", "John Doe", "123 Main St", photo, DateTime.Now);
        var propertyImage = new Image("img2", "/images/house.jpg", true);
        var property = new Property(
            "prop1",
            "Beautiful House",
            "456 Oak Ave",
            250000m,
            "PROP001",
            "Description 1",
            2020,
            200,
            owner,
            propertyImage
        );

        // Act
        var result = PropertyMap.ToModel(property);

        // Assert
        result.Should().NotBeNull();
        result.IdProperty.Should().Be(property.IdProperty);
        result.Name.Should().Be(property.Name);
        result.Address.Should().Be(property.Address);
        result.Price.Should().Be(property.Price);
        result.CodeInternal.Should().Be(property.CodeInternal);
        result.Year.Should().Be(property.Year);
        result.Owner.Should().NotBeNull();
        result.Owner.Name.Should().Be(owner.Name);
    }

    [Test]
    public void ToEntity_WithValidPropertyModel_ShouldReturnProperty()
    {
        // Arrange
        var photoModel = new ImageModel
        {
            IdImage = "img1",
            File = "/images/owner.jpg",
            Enabled = true,
        };
        var ownerModel = new OwnerModel
        {
            IdOwner = "owner1",
            Name = "John Doe",
            Address = "123 Main St",
            Photo = photoModel,
            Birthday = DateTime.Now,
        };
        var imageModel = new ImageModel
        {
            IdImage = "img2",
            File = "/images/house.jpg",
            Enabled = true,
        };
        var propertyModel = new PropertyModel
        {
            IdProperty = "prop1",
            Name = "Beautiful House",
            Address = "456 Oak Ave",
            Price = 250000m,
            CodeInternal = "PROP001",
            Year = 2020,
            Owner = ownerModel,
            Image = imageModel,
        };

        // Act
        var result = PropertyMap.ToEntity(propertyModel);

        // Assert
        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyModel.IdProperty);
        result.Name.Should().Be(propertyModel.Name);
        result.Address.Should().Be(propertyModel.Address);
        result.Price.Should().Be(propertyModel.Price);
        result.CodeInternal.Should().Be(propertyModel.CodeInternal);
        result.Year.Should().Be(propertyModel.Year);
        result.Owner.Should().NotBeNull();
        result.Image.Should().NotBeNull();
    }

    [Test]
    public void ToEntity_WithNullIdProperty_ShouldReturnPropertyWithEmptyId()
    {
        // Arrange
        var photoModel = new ImageModel
        {
            IdImage = "img1",
            File = "/images/owner.jpg",
            Enabled = true,
        };
        var ownerModel = new OwnerModel
        {
            IdOwner = "owner1",
            Name = "John Doe",
            Address = "123 Main St",
            Photo = photoModel,
            Birthday = DateTime.Now,
        };
        var imageModel = new ImageModel
        {
            IdImage = "img2",
            File = "/images/house.jpg",
            Enabled = true,
        };
        var propertyModel = new PropertyModel
        {
            IdProperty = null!,
            Name = "House",
            Address = "Address",
            Price = 100000m,
            CodeInternal = "CODE1",
            Year = 2020,
            Owner = ownerModel,
            Image = imageModel,
        };

        // Act
        var result = PropertyMap.ToEntity(propertyModel);

        // Assert
        result.Should().NotBeNull();
        result.IdProperty.Should().BeEmpty();
        result.Name.Should().Be(propertyModel.Name);
    }

    [Test]
    public void CreateToModel_WithValidCreateProperty_ShouldReturnPropertyModel()
    {
        // Arrange
        var createProperty = new CreateProperty
        {
            Name = "Modern Apartment",
            Address = "789 Elm St",
            Price = 180000m,
            CodeInternal = "PROP002",
            Year = 2022,
        };
        var ownerId = "507f1f77bcf86cd799439011";
        var imageId = "507f1f77bcf86cd799439012";

        // Act
        var result = PropertyMap.CreateToModel(createProperty, ownerId, imageId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(createProperty.Name);
        result.Address.Should().Be(createProperty.Address);
        result.Price.Should().Be(createProperty.Price);
        result.CodeInternal.Should().Be(createProperty.CodeInternal);
        result.Year.Should().Be(createProperty.Year);
        result.OwnerId.Should().Be(ownerId);
        result.ImageId.Should().Be(imageId);
    }

    [Test]
    public void ToModel_ThenToEntity_ShouldReturnEquivalentProperty()
    {
        // Arrange
        var photo = new Image("img1", "/images/owner.jpg", true);
        var owner = new Owner("owner1", "John Doe", "123 Main St", photo, DateTime.Now);
        var propertyImage = new Image("img2", "/images/house.jpg", true);
        var originalProperty = new Property(
            "prop1",
            "House",
            "Address",
            100000m,
            "CODE1",
            "Description 1",
            2020,
            200,
            owner,
            propertyImage
        );

        // Act
        var model = PropertyMap.ToModel(originalProperty);
        // Add the image to the model since ToModel doesn't include it
        model.Image = ImageMap.EntityToModel(propertyImage);
        var resultProperty = PropertyMap.ToEntity(model);

        // Assert
        resultProperty.Should().NotBeNull();
        resultProperty.IdProperty.Should().Be(originalProperty.IdProperty);
        resultProperty.Name.Should().Be(originalProperty.Name);
        resultProperty.Address.Should().Be(originalProperty.Address);
        resultProperty.Price.Should().Be(originalProperty.Price);
        resultProperty.Year.Should().Be(originalProperty.Year);
    }

    [Test]
    public void CreateToModel_WithDifferentData_ShouldReturnPropertyModel()
    {
        // Arrange
        var createProperty = new CreateProperty
        {
            Name = "Luxury Villa",
            Address = "999 Beach Rd",
            Price = 1500000m,
            CodeInternal = "PROP003",
            Year = 2023,
        };
        var ownerId = "507f1f77bcf86cd799439013";
        var imageId = "507f1f77bcf86cd799439014";

        // Act
        var result = PropertyMap.CreateToModel(createProperty, ownerId, imageId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Luxury Villa");
        result.Price.Should().Be(1500000m);
        result.Year.Should().Be(2023);
    }

    [Test]
    public void ToModel_WithDifferentProperty_ShouldReturnCorrectModel()
    {
        // Arrange
        var photo = new Image("img3", "/images/owner2.jpg", false);
        var owner = new Owner("owner2", "Jane Smith", "321 Pine St", photo, DateTime.Now);
        var propertyImage = new Image("img4", "/images/apartment.jpg", true);
        var property = new Property(
            "prop2",
            "Cozy Apartment",
            "111 Maple Dr",
            150000m,
            "PROP004",
            "Description 2",
            2019,
            120,
            owner,
            propertyImage
        );

        // Act
        var result = PropertyMap.ToModel(property);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Cozy Apartment");
        result.Price.Should().Be(150000m);
        result.CodeInternal.Should().Be("PROP004");
    }
}
