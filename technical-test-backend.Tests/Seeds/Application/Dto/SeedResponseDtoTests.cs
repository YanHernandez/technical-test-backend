using FluentAssertions;
using Module.Seeds;

namespace technical_test_backend.Tests.Seeds.Application.Dto;

[TestFixture]
public class SeedResponseDtoTests
{
    [Test]
    public void SeedResponseDto_ShouldInitializeAllProperties()
    {
        // Arrange & Act
        var dto = new SeedResponseDto
        {
            PropertiesCreated = 50,
            Message = "Successfully created 50 properties"
        };

        // Assert
        dto.PropertiesCreated.Should().Be(50);
        dto.Message.Should().Be("Successfully created 50 properties");
    }

    [Test]
    public void SeedResponseDto_ShouldAllowZeroPropertiesCreated()
    {
        // Arrange & Act
        var dto = new SeedResponseDto
        {
            PropertiesCreated = 0,
            Message = "No properties created"
        };

        // Assert
        dto.PropertiesCreated.Should().Be(0);
        dto.Message.Should().Be("No properties created");
    }

    [Test]
    public void SeedResponseDto_ShouldAllowNullMessage()
    {
        // Arrange & Act
        var dto = new SeedResponseDto
        {
            PropertiesCreated = 10,
            Message = null!
        };

        // Assert
        dto.PropertiesCreated.Should().Be(10);
        dto.Message.Should().BeNull();
    }

    [Test]
    public void SeedResponseDto_ShouldAllowLargePropertiesCreated()
    {
        // Arrange & Act
        var dto = new SeedResponseDto
        {
            PropertiesCreated = 1000,
            Message = "Successfully created 1000 properties"
        };

        // Assert
        dto.PropertiesCreated.Should().Be(1000);
        dto.Message.Should().Be("Successfully created 1000 properties");
    }
}
