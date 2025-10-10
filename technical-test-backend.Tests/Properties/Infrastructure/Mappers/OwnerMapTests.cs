using FluentAssertions;
using Module.Images;
using Module.Properties;

namespace technical_test_backend.Tests.Properties.Infrastructure.Mappers;

[TestFixture]
public class OwnerMapTests
{
    [Test]
    public void EntityToModel_WithValidOwner_ShouldReturnOwnerModel()
    {
        // Arrange
        var photo = new Image("img1", "/images/owner.jpg", true);
        var owner = new Owner("507f1f77bcf86cd799439011", "John Doe", "123 Main St", photo, new DateTime(1990, 5, 15));

        // Act
        var result = OwnerMap.EntityToModel(owner);

        // Assert
        result.Should().NotBeNull();
        result.IdOwner.Should().Be(owner.IdOwner);
        result.Name.Should().Be(owner.Name);
        result.Address.Should().Be(owner.Address);
        result.Birthday.Should().Be(owner.Birthday);
        result.Photo.Should().NotBeNull();
        result.Photo.File.Should().Be(photo.File);
    }

    [Test]
    public void ModelToEntity_WithValidOwnerModel_ShouldReturnOwner()
    {
        // Arrange
        var photoModel = new ImageModel
        {
            IdImage = "img1",
            File = "/images/owner.jpg",
            Enabled = true
        };

        var ownerModel = new OwnerModel
        {
            IdOwner = "507f1f77bcf86cd799439011",
            Name = "John Doe",
            Address = "123 Main St",
            Photo = photoModel,
            Birthday = new DateTime(1990, 5, 15)
        };

        // Act
        var result = OwnerMap.ModelToEntity(ownerModel);

        // Assert
        result.Should().NotBeNull();
        result.IdOwner.Should().Be(ownerModel.IdOwner);
        result.Name.Should().Be(ownerModel.Name);
        result.Address.Should().Be(ownerModel.Address);
        result.Birthday.Should().Be(ownerModel.Birthday);
        result.Photo.Should().NotBeNull();
        result.Photo.File.Should().Be(photoModel.File);
    }

    [Test]
    public void ModelToEntity_WithNullIdOwner_ShouldReturnOwnerWithEmptyId()
    {
        // Arrange
        var photoModel = new ImageModel
        {
            IdImage = "img1",
            File = "/images/owner.jpg",
            Enabled = true
        };

        var ownerModel = new OwnerModel
        {
            IdOwner = null!,
            Name = "John Doe",
            Address = "123 Main St",
            Photo = photoModel,
            Birthday = new DateTime(1990, 5, 15)
        };

        // Act
        var result = OwnerMap.ModelToEntity(ownerModel);

        // Assert
        result.Should().NotBeNull();
        result.IdOwner.Should().BeEmpty();
        result.Name.Should().Be(ownerModel.Name);
    }

    [Test]
    public void CreateToModel_WithValidCreateOwner_ShouldReturnOwnerModel()
    {
        // Arrange
        var createOwner = new CreateOwner
        {
            Name = "Jane Smith",
            Address = "456 Oak Ave",
            Birthday = new DateTime(1985, 10, 20)
        };
        var imageId = "507f1f77bcf86cd799439012";

        // Act
        var result = OwnerMap.CreateToModel(createOwner, imageId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(createOwner.Name);
        result.Address.Should().Be(createOwner.Address);
        result.Birthday.Should().Be(createOwner.Birthday);
        result.ImageId.Should().Be(imageId);
    }

    [Test]
    public void EntityToModel_ThenModelToEntity_ShouldReturnEquivalentOwner()
    {
        // Arrange
        var photo = new Image("img1", "/images/owner.jpg", true);
        var originalOwner = new Owner("507f1f77bcf86cd799439011", "John Doe", "123 Main St", photo, new DateTime(1990, 5, 15));

        // Act
        var model = OwnerMap.EntityToModel(originalOwner);
        var resultOwner = OwnerMap.ModelToEntity(model);

        // Assert
        resultOwner.Should().NotBeNull();
        resultOwner.IdOwner.Should().Be(originalOwner.IdOwner);
        resultOwner.Name.Should().Be(originalOwner.Name);
        resultOwner.Address.Should().Be(originalOwner.Address);
        resultOwner.Birthday.Should().Be(originalOwner.Birthday);
    }

    [Test]
    public void CreateToModel_WithDifferentData_ShouldReturnOwnerModel()
    {
        // Arrange
        var createOwner = new CreateOwner
        {
            Name = "Bob Johnson",
            Address = "789 Elm St",
            Birthday = new DateTime(1975, 3, 10)
        };
        var imageId = "507f1f77bcf86cd799439013";

        // Act
        var result = OwnerMap.CreateToModel(createOwner, imageId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Bob Johnson");
        result.Address.Should().Be("789 Elm St");
        result.ImageId.Should().Be(imageId);
    }
}
