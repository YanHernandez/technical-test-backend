using FluentAssertions;
using Module.Images;
using System.ComponentModel.DataAnnotations;

namespace technical_test_backend.Tests.Images.Infrastructure;

[TestFixture]
public class ImageModelTests
{
    [Test]
    public void ImageModel_WithValidData_ShouldCreateInstance()
    {
        // Arrange & Act
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439011",
            File = "/images/test.jpg",
            Enabled = true
        };

        // Assert
        imageModel.Should().NotBeNull();
        imageModel.IdImage.Should().Be("507f1f77bcf86cd799439011");
        imageModel.File.Should().Be("/images/test.jpg");
        imageModel.Enabled.Should().BeTrue();
    }

    [Test]
    public void ImageModel_WithDisabledState_ShouldCreateDisabledInstance()
    {
        // Arrange & Act
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439012",
            File = "/images/disabled.jpg",
            Enabled = false
        };

        // Assert
        imageModel.Should().NotBeNull();
        imageModel.Enabled.Should().BeFalse();
    }

    [Test]
    public void ImageModel_FileProperty_ShouldHaveRequiredAttribute()
    {
        // Arrange
        var property = typeof(ImageModel).GetProperty("File");

        // Act
        var requiredAttribute = property?.GetCustomAttributes(typeof(RequiredAttribute), false)
            .FirstOrDefault() as RequiredAttribute;

        // Assert
        requiredAttribute.Should().NotBeNull();
        requiredAttribute!.ErrorMessage.Should().Be("File URL is required");
    }

    [Test]
    public void ImageModel_IdImageProperty_ShouldHaveBsonIdAttribute()
    {
        // Arrange
        var property = typeof(ImageModel).GetProperty("IdImage");

        // Act
        var attributes = property?.GetCustomAttributes(false);

        // Assert
        attributes.Should().NotBeNull();
        attributes.Should().Contain(a => a.GetType().Name == "BsonIdAttribute");
    }

    [Test]
    public void ImageModel_IdImageProperty_ShouldHaveBsonRepresentationAttribute()
    {
        // Arrange
        var property = typeof(ImageModel).GetProperty("IdImage");

        // Act
        var attributes = property?.GetCustomAttributes(false);

        // Assert
        attributes.Should().NotBeNull();
        attributes.Should().Contain(a => a.GetType().Name == "BsonRepresentationAttribute");
    }

    [Test]
    public void ImageModel_Class_ShouldHaveBsonIgnoreExtraElementsAttribute()
    {
        // Arrange
        var type = typeof(ImageModel);

        // Act
        var attributes = type.GetCustomAttributes(false);

        // Assert
        attributes.Should().NotBeNull();
        attributes.Should().Contain(a => a.GetType().Name == "BsonIgnoreExtraElementsAttribute");
    }

    [Test]
    public void ImageModel_Properties_ShouldBeSettable()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = "id1",
            File = "file1.jpg",
            Enabled = true
        };

        // Act
        imageModel.IdImage = "id2";
        imageModel.File = "file2.jpg";
        imageModel.Enabled = false;

        // Assert
        imageModel.IdImage.Should().Be("id2");
        imageModel.File.Should().Be("file2.jpg");
        imageModel.Enabled.Should().BeFalse();
    }

    [Test]
    public void ImageModel_WithNullFile_ShouldFailValidation()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439011",
            File = null!,
            Enabled = true
        };

        var context = new ValidationContext(imageModel);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(imageModel, context, results, true);

        // Assert
        isValid.Should().BeFalse();
        results.Should().ContainSingle();
        results[0].ErrorMessage.Should().Be("File URL is required");
    }

    [Test]
    public void ImageModel_WithValidFile_ShouldPassValidation()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439011",
            File = "/images/test.jpg",
            Enabled = true
        };

        var context = new ValidationContext(imageModel);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(imageModel, context, results, true);

        // Assert
        isValid.Should().BeTrue();
        results.Should().BeEmpty();
    }

    [Test]
    public void ImageModel_WithEmptyFile_ShouldFailValidation()
    {
        // Arrange
        var imageModel = new ImageModel
        {
            IdImage = "507f1f77bcf86cd799439011",
            File = string.Empty,
            Enabled = true
        };

        var context = new ValidationContext(imageModel);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(imageModel, context, results, true);

        // Assert
        isValid.Should().BeFalse();
        results.Should().ContainSingle();
    }
}
