using FluentAssertions;
using Module.Images;

namespace technical_test_backend.Tests.Images.Domain;

[TestFixture]
public class BuketTests
{
    [Test]
    public void Constructor_WithValidParameters_ShouldCreateBuket()
    {
        // Arrange
        var idImage = "507f1f77bcf86cd799439011";
        var file = "/images/test.jpg";
        var enabled = true;

        // Act
        var buket = new Buket(idImage, file, enabled);

        // Assert
        buket.Should().NotBeNull();
        buket.IdImage.Should().Be(idImage);
        buket.File.Should().Be(file);
        buket.Enabled.Should().Be(enabled);
    }

    [Test]
    public void Constructor_WithDisabledBuket_ShouldCreateDisabledBuket()
    {
        // Arrange
        var idImage = "507f1f77bcf86cd799439012";
        var file = "/images/disabled.jpg";
        var enabled = false;

        // Act
        var buket = new Buket(idImage, file, enabled);

        // Assert
        buket.Should().NotBeNull();
        buket.IdImage.Should().Be(idImage);
        buket.File.Should().Be(file);
        buket.Enabled.Should().BeFalse();
    }

    [Test]
    public void Constructor_WithEmptyStrings_ShouldCreateBuket()
    {
        // Arrange
        var idImage = string.Empty;
        var file = string.Empty;
        var enabled = true;

        // Act
        var buket = new Buket(idImage, file, enabled);

        // Assert
        buket.Should().NotBeNull();
        buket.IdImage.Should().BeEmpty();
        buket.File.Should().BeEmpty();
        buket.Enabled.Should().BeTrue();
    }

    [Test]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var buket = new Buket("id1", "file1.jpg", true);
        var newIdImage = "id2";
        var newFile = "file2.jpg";
        var newEnabled = false;

        // Act
        buket.IdImage = newIdImage;
        buket.File = newFile;
        buket.Enabled = newEnabled;

        // Assert
        buket.IdImage.Should().Be(newIdImage);
        buket.File.Should().Be(newFile);
        buket.Enabled.Should().Be(newEnabled);
    }
}
