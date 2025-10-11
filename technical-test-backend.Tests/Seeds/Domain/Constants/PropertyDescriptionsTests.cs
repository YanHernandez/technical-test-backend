using FluentAssertions;
using Module.Seeds;

namespace technical_test_backend.Tests.Seeds.Domain.Constants;

[TestFixture]
public class PropertyDescriptionsTests
{
    [Test]
    public void PropertyDescriptions_ShouldHaveDescriptions()
    {
        // Arrange & Act
        var descriptions = PropertyDescriptions.Descriptions;

        // Assert
        descriptions.Should().NotBeNull();
        descriptions.Should().NotBeEmpty();
    }

    [Test]
    public void PropertyDescriptions_ShouldHave10Descriptions()
    {
        // Arrange & Act
        var descriptions = PropertyDescriptions.Descriptions;

        // Assert
        descriptions.Length.Should().Be(10);
    }

    [Test]
    public void PropertyDescriptions_AllDescriptionsShouldNotBeEmpty()
    {
        // Arrange & Act
        var descriptions = PropertyDescriptions.Descriptions;

        // Assert
        foreach (var description in descriptions)
        {
            description.Should().NotBeNullOrWhiteSpace();
        }
    }

    [Test]
    public void PropertyDescriptions_AllDescriptionsShouldHaveMinimumLength()
    {
        // Arrange & Act
        var descriptions = PropertyDescriptions.Descriptions;

        // Assert
        foreach (var description in descriptions)
        {
            description.Length.Should().BeGreaterThan(100);
        }
    }

    [Test]
    public void PropertyDescriptions_ShouldBeAccessible()
    {
        // Arrange & Act
        var firstDescription = PropertyDescriptions.Descriptions[0];
        var lastDescription = PropertyDescriptions.Descriptions[9];

        // Assert
        firstDescription.Should().NotBeNullOrWhiteSpace();
        lastDescription.Should().NotBeNullOrWhiteSpace();
    }
}
