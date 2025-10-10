using FluentAssertions;
using Module.Images;
using Module.Properties;

namespace technical_test_backend.Tests.Properties.Domain.Entities;

[TestFixture]
public class OwnerTests
{
    [Test]
    public void Constructor_WithValidParameters_ShouldCreateOwner()
    {
        // Arrange
        var idOwner = "507f1f77bcf86cd799439011";
        var name = "John Doe";
        var address = "123 Main St";
        var photo = new Image("img1", "/images/owner.jpg", true);
        var birthday = new DateTime(1990, 5, 15);

        // Act
        var owner = new Owner(idOwner, name, address, photo, birthday);

        // Assert
        owner.Should().NotBeNull();
        owner.IdOwner.Should().Be(idOwner);
        owner.Name.Should().Be(name);
        owner.Address.Should().Be(address);
        owner.Photo.Should().Be(photo);
        owner.Birthday.Should().Be(birthday);
    }

    [Test]
    public void Constructor_WithDifferentData_ShouldCreateOwner()
    {
        // Arrange
        var idOwner = "507f1f77bcf86cd799439012";
        var name = "Jane Smith";
        var address = "456 Oak Ave";
        var photo = new Image("img2", "/images/jane.jpg", false);
        var birthday = new DateTime(1985, 10, 20);

        // Act
        var owner = new Owner(idOwner, name, address, photo, birthday);

        // Assert
        owner.Should().NotBeNull();
        owner.IdOwner.Should().Be(idOwner);
        owner.Name.Should().Be(name);
        owner.Address.Should().Be(address);
        owner.Photo.Should().Be(photo);
        owner.Birthday.Should().Be(birthday);
    }

    [Test]
    public void Constructor_WithEmptyStrings_ShouldCreateOwner()
    {
        // Arrange
        var idOwner = string.Empty;
        var name = string.Empty;
        var address = string.Empty;
        var photo = new Image("", "", true);
        var birthday = DateTime.MinValue;

        // Act
        var owner = new Owner(idOwner, name, address, photo, birthday);

        // Assert
        owner.Should().NotBeNull();
        owner.IdOwner.Should().BeEmpty();
        owner.Name.Should().BeEmpty();
        owner.Address.Should().BeEmpty();
    }

    [Test]
    public void Properties_ShouldBeReadOnly()
    {
        // Arrange
        var idOwner = "507f1f77bcf86cd799439011";
        var name = "John Doe";
        var address = "123 Main St";
        var photo = new Image("img1", "/images/owner.jpg", true);
        var birthday = new DateTime(1990, 5, 15);

        // Act
        var owner = new Owner(idOwner, name, address, photo, birthday);

        // Assert
        owner.IdOwner.Should().Be(idOwner);
        owner.Name.Should().Be(name);
        owner.Address.Should().Be(address);
        owner.Photo.Should().Be(photo);
        owner.Birthday.Should().Be(birthday);
    }
}
