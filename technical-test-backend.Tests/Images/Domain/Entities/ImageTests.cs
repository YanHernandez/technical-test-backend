using FluentAssertions;
using Module.Images;

namespace technical_test_backend.Tests.Images.Domain;

[TestFixture]
public class ImageTests
{
    [Test]
    public void Constructor_WithValidParameters_ShouldCreateImage()
    {
        // Arrange
        var idImage = "507f1f77bcf86cd799439011";
        var file = "/images/test.jpg";
        var enabled = true;

        // Act
        var image = new Image(idImage, file, enabled);

        // Assert
        image.Should().NotBeNull();
        image.IdImage.Should().Be(idImage);
        image.File.Should().Be(file);
        image.Enabled.Should().Be(enabled);
    }

    [Test]
    public void Constructor_WithDisabledImage_ShouldCreateDisabledImage()
    {
        // Arrange
        var idImage = "507f1f77bcf86cd799439012";
        var file = "/images/disabled.jpg";
        var enabled = false;

        // Act
        var image = new Image(idImage, file, enabled);

        // Assert
        image.Should().NotBeNull();
        image.IdImage.Should().Be(idImage);
        image.File.Should().Be(file);
        image.Enabled.Should().BeFalse();
    }

    [Test]
    public void Constructor_WithEmptyStrings_ShouldCreateImage()
    {
        // Arrange
        var idImage = string.Empty;
        var file = string.Empty;
        var enabled = true;

        // Act
        var image = new Image(idImage, file, enabled);

        // Assert
        image.Should().NotBeNull();
        image.IdImage.Should().BeEmpty();
        image.File.Should().BeEmpty();
        image.Enabled.Should().BeTrue();
    }

    [Test]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var image = new Image("id1", "file1.jpg", true);
        var newIdImage = "id2";
        var newFile = "file2.jpg";
        var newEnabled = false;

        // Act
        image.IdImage = newIdImage;
        image.File = newFile;
        image.Enabled = newEnabled;

        // Assert
        image.IdImage.Should().Be(newIdImage);
        image.File.Should().Be(newFile);
        image.Enabled.Should().Be(newEnabled);
    }
}
