using AutoMapper;
using FluentAssertions;
using Module.Seeds;

namespace technical_test_backend.Tests.Seeds.Application.Mappings;

[TestFixture]
public class SeedProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SeedProfile>();
        });
        _mapper = config.CreateMapper();
    }

    [Test]
    public void SeedProfile_ShouldBeInstantiable()
    {
        // Arrange & Act
        var profile = new SeedProfile();

        // Assert
        profile.Should().NotBeNull();
    }

    [Test]
    public void Map_SeedRequestDto_To_SeedRequest_ShouldMapCorrectly()
    {
        // Arrange
        var dto = new SeedRequestDto { Count = 50 };

        // Act
        var result = _mapper.Map<SeedRequest>(dto);

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().Be(50);
    }

    [Test]
    public void Map_SeedRequestDto_WithDefaultCount_ShouldMapCorrectly()
    {
        // Arrange
        var dto = new SeedRequestDto();

        // Act
        var result = _mapper.Map<SeedRequest>(dto);

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().Be(30);
    }

    [Test]
    public void Map_SeedResponse_To_SeedResponseDto_ShouldMapCorrectly()
    {
        // Arrange
        var response = new SeedResponse
        {
            PropertiesCreated = 100,
            Message = "Successfully created 100 properties"
        };

        // Act
        var result = _mapper.Map<SeedResponseDto>(response);

        // Assert
        result.Should().NotBeNull();
        result.PropertiesCreated.Should().Be(100);
        result.Message.Should().Be("Successfully created 100 properties");
    }

    [Test]
    public void Map_SeedResponse_WithZeroProperties_ShouldMapCorrectly()
    {
        // Arrange
        var response = new SeedResponse
        {
            PropertiesCreated = 0,
            Message = "No properties created"
        };

        // Act
        var result = _mapper.Map<SeedResponseDto>(response);

        // Assert
        result.Should().NotBeNull();
        result.PropertiesCreated.Should().Be(0);
        result.Message.Should().Be("No properties created");
    }
}
