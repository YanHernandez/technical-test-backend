using FluentAssertions;
using Module.Seeds;

namespace technical_test_backend.Tests.Seeds.Domain.Entities;

[TestFixture]
public class SeedResponseTests
{
    [Test]
    public void SeedResponse_ShouldInitializeAllProperties()
    {
        // Arrange & Act
        var seedResponse = new SeedResponse
        {
            PropertiesCreated = 50,
            Message = "Successfully created 50 properties"
        };

        // Assert
        seedResponse.PropertiesCreated.Should().Be(50);
        seedResponse.Message.Should().Be("Successfully created 50 properties");
    }

    [Test]
    public void SeedResponse_ShouldAllowZeroPropertiesCreated()
    {
        // Arrange & Act
        var seedResponse = new SeedResponse
        {
            PropertiesCreated = 0,
            Message = "No properties created"
        };

        // Assert
        seedResponse.PropertiesCreated.Should().Be(0);
        seedResponse.Message.Should().Be("No properties created");
    }

    [Test]
    public void SeedResponse_ShouldAllowNullMessage()
    {
        // Arrange & Act
        var seedResponse = new SeedResponse
        {
            PropertiesCreated = 10,
            Message = null!
        };

        // Assert
        seedResponse.PropertiesCreated.Should().Be(10);
        seedResponse.Message.Should().BeNull();
    }
}
