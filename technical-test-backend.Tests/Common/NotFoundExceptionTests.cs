using FluentAssertions;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Common;

[TestFixture]
public class NotFoundExceptionTests
{
    [Test]
    public void Constructor_WithEntityAndId_ShouldSetCorrectMessage()
    {
        // Arrange
        var entity = "Property";
        var id = "12345";
        var expectedMessage = "Property with id 12345 was not found.";

        // Act
        var exception = new NotFoundException(entity, id);

        // Assert
        exception.Should().NotBeNull();
        exception.Message.Should().Be(expectedMessage);
    }

    [Test]
    public void Constructor_WithDifferentValues_ShouldFormatMessageCorrectly()
    {
        // Arrange
        var entity = "User";
        var id = "abc-def-ghi";
        var expectedMessage = "User with id abc-def-ghi was not found.";

        // Act
        var exception = new NotFoundException(entity, id);

        // Assert
        exception.Message.Should().Be(expectedMessage);
    }

    [Test]
    public void NotFoundException_ShouldBeException()
    {
        // Arrange
        var entity = "Order";
        var id = "999";

        // Act
        var exception = new NotFoundException(entity, id);

        // Assert
        exception.Should().BeAssignableTo<Exception>();
    }

    [Test]
    public void NotFoundException_CanBeThrown()
    {
        // Arrange
        var entity = "Product";
        var id = "prod-123";

        // Act
        Action act = () => throw new NotFoundException(entity, id);

        // Assert
        act.Should().Throw<NotFoundException>()
            .WithMessage("Product with id prod-123 was not found.");
    }

    [Test]
    public void NotFoundException_WithEmptyStrings_ShouldStillWork()
    {
        // Arrange
        var entity = "";
        var id = "";
        var expectedMessage = " with id  was not found.";

        // Act
        var exception = new NotFoundException(entity, id);

        // Assert
        exception.Message.Should().Be(expectedMessage);
    }
}
