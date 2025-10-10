using FluentAssertions;
using Module.Images;

namespace technical_test_backend.Tests.Images.Infrastructure;

[TestFixture]
public class ImageMapTests
{
    [Test]
    public void EntityToModel_WithValidImage_ShouldReturnImageModel()
    {
        // Arrange
        var image = new Image("507f1f77bcf86cd799439011", "/images/test.jpg", true);

        // Act
        var result = ImageMap.EntityToModel(image);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(image.IdImage);
        result.File.Should().Be(image.File);
        result.Enabled.Should().Be(image.Enabled);
    }

    [Test]
    public void EntityToModel_WithDisabledImage_ShouldReturnDisabledImageModel()
    {
        // Arrange
        var image = new Image("507f1f77bcf86cd799439012", "/images/disabled.jpg", false);

        // Act
        var result = ImageMap.EntityToModel(image);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(image.IdImage);
        result.File.Should().Be(image.File);
        result.Enabled.Should().BeFalse();
    }

    [Test]
    public void ModelToEntity_WithValidImageModel_ShouldReturnImage()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439011",
            File = "/images/test.jpg",
            Enabled = true
        };

        // Act
        var result = ImageMap.ModelToEntity(imageModel);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(imageModel.IdImage);
        result.File.Should().Be(imageModel.File);
        result.Enabled.Should().Be(imageModel.Enabled);
    }

    [Test]
    public void ModelToEntity_WithNullIdImage_ShouldReturnImageWithEmptyId()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = null!,
            File = "/images/test.jpg",
            Enabled = true
        };

        // Act
        var result = ImageMap.ModelToEntity(imageModel);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().BeEmpty();
        result.File.Should().Be(imageModel.File);
        result.Enabled.Should().BeTrue();
    }

    [Test]
    public void ModelToEntity_WithDisabledImageModel_ShouldReturnDisabledImage()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439012",
            File = "/images/disabled.jpg",
            Enabled = false
        };

        // Act
        var result = ImageMap.ModelToEntity(imageModel);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(imageModel.IdImage);
        result.File.Should().Be(imageModel.File);
        result.Enabled.Should().BeFalse();
    }

    [Test]
    public void CreateToModel_WithValidFilePath_ShouldReturnEnabledImageModel()
    {
        // Arrange
        var filePath = "/images/new-image.jpg";

        // Act
        var result = ImageMap.CreateToModel(filePath);

        // Assert
        result.Should().NotBeNull();
        result.File.Should().Be(filePath);
        result.Enabled.Should().BeTrue();
        result.IdImage.Should().BeNull();
    }

    [Test]
    public void CreateToModel_WithDifferentFilePath_ShouldReturnImageModelWithCorrectPath()
    {
        // Arrange
        var filePath = "/images/photo.png";

        // Act
        var result = ImageMap.CreateToModel(filePath);

        // Assert
        result.Should().NotBeNull();
        result.File.Should().Be(filePath);
        result.Enabled.Should().BeTrue();
    }

    [Test]
    public void CreateToModel_WithEmptyFilePath_ShouldReturnImageModelWithEmptyFile()
    {
        // Arrange
        var filePath = string.Empty;

        // Act
        var result = ImageMap.CreateToModel(filePath);

        // Assert
        result.Should().NotBeNull();
        result.File.Should().BeEmpty();
        result.Enabled.Should().BeTrue();
    }

    [Test]
    public void EntityToModel_ThenModelToEntity_ShouldReturnEquivalentImage()
    {
        // Arrange
        var originalImage = new Image("507f1f77bcf86cd799439011", "/images/test.jpg", true);

        // Act
        var model = ImageMap.EntityToModel(originalImage);
        var resultImage = ImageMap.ModelToEntity(model);

        // Assert
        resultImage.Should().NotBeNull();
        resultImage.IdImage.Should().Be(originalImage.IdImage);
        resultImage.File.Should().Be(originalImage.File);
        resultImage.Enabled.Should().Be(originalImage.Enabled);
    }

    [Test]
    public void CreateToModel_MultipleFiles_ShouldCreateMultipleModels()
    {
        // Arrange
        var filePath1 = "/images/file1.jpg";
        var filePath2 = "/images/file2.png";

        // Act
        var result1 = ImageMap.CreateToModel(filePath1);
        var result2 = ImageMap.CreateToModel(filePath2);

        // Assert
        result1.Should().NotBeNull();
        result1.File.Should().Be(filePath1);
        result2.Should().NotBeNull();
        result2.File.Should().Be(filePath2);
        result1.Enabled.Should().BeTrue();
        result2.Enabled.Should().BeTrue();
    }
}
