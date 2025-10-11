using FluentAssertions;
using Module.Seeds;

namespace technical_test_backend.Tests.Seeds.Application.Dto;

[TestFixture]
public class SeedRequestDtoTests
{
    [Test]
    public void SeedRequestDto_ShouldHaveDefaultCount()
    {
        // Arrange & Act
        var dto = new SeedRequestDto();

        // Assert
        dto.Count.Should().Be(30);
    }

    [Test]
    public void SeedRequestDto_ShouldAllowCustomCount()
    {
        // Arrange & Act
        var dto = new SeedRequestDto { Count = 100 };

        // Assert
        dto.Count.Should().Be(100);
    }

    [Test]
    public void SeedRequestDto_ShouldAllowZeroCount()
    {
        // Arrange & Act
        var dto = new SeedRequestDto { Count = 0 };

        // Assert
        dto.Count.Should().Be(0);
    }

    [Test]
    public void SeedRequestDto_ShouldAllowLargeCount()
    {
        // Arrange & Act
        var dto = new SeedRequestDto { Count = 1000 };

        // Assert
        dto.Count.Should().Be(1000);
    }
}
