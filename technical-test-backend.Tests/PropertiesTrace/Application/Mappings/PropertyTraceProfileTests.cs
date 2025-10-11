using AutoMapper;
using FluentAssertions;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.PropertiesTrace.Application.Mappings;

[TestFixture]
public class PropertyTraceProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PropertyTraceProfile>();
        });
        _mapper = config.CreateMapper();
    }

    [Test]
    public void PropertyTraceProfile_ShouldBeInstantiable()
    {
        // Arrange & Act
        var profile = new PropertyTraceProfile();

        // Assert
        profile.Should().NotBeNull();
    }

    [Test]
    public void Map_CreatePropertyTraceDto_To_CreatePropertyTrace_ShouldMapCorrectly()
    {
        // Arrange
        var dto = new CreatePropertyTraceDto
        {
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        // Act
        var result = _mapper.Map<CreatePropertyTrace>(dto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Armando Hernandez");
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);
        result.IdProperty.Should().Be("XDF123");
    }

    [Test]
    public void Map_CreatePropertyTrace_To_CreatePropertyTraceDto_ShouldMapCorrectly()
    {
        // Arrange
        var entity = new CreatePropertyTrace
        {
            Name = "Test Name",
            DateSale = new DateTime(2024, 5, 15),
            Value = 100000m,
            Tax = 1000m,
            IdProperty = "prop123"
        };

        // Act
        var result = _mapper.Map<CreatePropertyTraceDto>(entity);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Name");
        result.DateSale.Should().Be(new DateTime(2024, 5, 15));
        result.Value.Should().Be(100000m);
        result.Tax.Should().Be(1000m);
        result.IdProperty.Should().Be("prop123");
    }

    [Test]
    public void Map_UpdatePropertyTraceDto_To_UpdatePropertyTrace_ShouldMapCorrectly()
    {
        // Arrange
        var dto = new UpdatePropertyTraceDto
        {
            Name = "Updated Name",
            DateSale = new DateTime(2025, 12, 31),
            Value = 300000000m,
            Tax = 3000m,
            IdProperty = "ABC456"
        };

        // Act
        var result = _mapper.Map<UpdatePropertyTrace>(dto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Updated Name");
        result.DateSale.Should().Be(new DateTime(2025, 12, 31));
        result.Value.Should().Be(300000000m);
        result.Tax.Should().Be(3000m);
        result.IdProperty.Should().Be("ABC456");
    }

    [Test]
    public void Map_UpdatePropertyTrace_To_UpdatePropertyTraceDto_ShouldMapCorrectly()
    {
        // Arrange
        var entity = new UpdatePropertyTrace
        {
            Name = "Another Name",
            DateSale = new DateTime(2024, 1, 1),
            Value = 150000m,
            Tax = 1500m,
            IdProperty = "prop456"
        };

        // Act
        var result = _mapper.Map<UpdatePropertyTraceDto>(entity);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Another Name");
        result.DateSale.Should().Be(new DateTime(2024, 1, 1));
        result.Value.Should().Be(150000m);
        result.Tax.Should().Be(1500m);
        result.IdProperty.Should().Be("prop456");
    }

    [Test]
    public void Map_PropertyTrace_To_PropertyTraceDto_ShouldMapCorrectly()
    {
        // Arrange
        var entity = new PropertyTrace(
            "trace123",
            new DateTime(2025, 10, 9),
            "Armando Hernandez",
            250000000m,
            2500m
        );

        // Act
        var result = _mapper.Map<PropertyTraceDto>(entity);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be("trace123");
        result.Name.Should().Be("Armando Hernandez");
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);
    }

}
