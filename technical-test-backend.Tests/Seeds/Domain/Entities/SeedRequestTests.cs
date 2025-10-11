using FluentAssertions;
using Module.Seeds;

namespace technical_test_backend.Tests.Seeds.Domain.Entities;

[TestFixture]
public class SeedRequestTests
{
    [Test]
    public void SeedRequest_ShouldHaveDefaultCount()
    {
        // Arrange & Act
        var seedRequest = new SeedRequest();

        // Assert
        seedRequest.Count.Should().Be(30);
    }

    [Test]
    public void SeedRequest_ShouldAllowCustomCount()
    {
        // Arrange & Act
        var seedRequest = new SeedRequest { Count = 100 };

        // Assert
        seedRequest.Count.Should().Be(100);
    }

    [Test]
    public void SeedRequest_ShouldAllowZeroCount()
    {
        // Arrange & Act
        var seedRequest = new SeedRequest { Count = 0 };

        // Assert
        seedRequest.Count.Should().Be(0);
    }
}
