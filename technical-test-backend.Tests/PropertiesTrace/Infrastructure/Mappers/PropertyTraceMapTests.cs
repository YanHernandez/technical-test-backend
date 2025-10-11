using FluentAssertions;
using Module.Images;
using Module.Properties;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.PropertiesTrace.Infrastructure.Mappers;

[TestFixture]
public class PropertyTraceMapTests
{
    [Test]
    public void ToModel_WithValidPropertyTrace_ShouldMapToModel()
    {
        // Arrange
        var property = new Property(
            "prop123",
            "Test Property",
            "123 Test St",
            100000m,
            "CODE001",
            "Description",
            2023,
            200m,
            null!,
            new Image("img123", "property.jpg", true)
        );

        var propertyTrace = new PropertyTrace(
            "trace123",
            new DateTime(2025, 10, 9),
            "Armando Hernandez",
            250000000m,
            2500m
        )
        {
            Property = property
        };

        // Act
        var result = PropertyTraceMap.ToModel(propertyTrace);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be("trace123");
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Name.Should().Be("Armando Hernandez");
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);
        result.PropertyId.Should().Be("prop123");
    }

    [Test]
    public void ToModel_WithMinimalData_ShouldMapToModel()
    {
        // Arrange
        var property = new Property(
            "prop1",
            "Prop",
            "Address",
            0m,
            "CODE",
            "Desc",
            2020,
            0m,
            null!,
            null!
        );

        var propertyTrace = new PropertyTrace("trace1", DateTime.MinValue, "", 0m, 0m)
        {
            Property = property
        };

        // Act
        var result = PropertyTraceMap.ToModel(propertyTrace);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be("trace1");
        result.PropertyId.Should().Be("prop1");
    }

    [Test]
    public void ToEntity_WithValidPropertyTraceModel_ShouldMapToEntity()
    {
        // Arrange
        var propertyTraceModel = new PropertyTraceModel
        {
            IdPropertyTrace = "trace123",
            DateSale = new DateTime(2025, 10, 9),
            Name = "Armando Hernandez",
            Value = 250000000m,
            Tax = 2500m,
            PropertyId = "prop123"
        };

        // Act
        var result = PropertyTraceMap.ToEntity(propertyTraceModel);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be("trace123");
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Name.Should().Be("Armando Hernandez");
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);
    }

    [Test]
    public void ToEntity_WithNullId_ShouldMapToEntityWithEmptyString()
    {
        // Arrange
        var propertyTraceModel = new PropertyTraceModel
        {
            IdPropertyTrace = null,
            DateSale = new DateTime(2025, 10, 9),
            Name = "Test",
            Value = 100m,
            Tax = 10m,
            PropertyId = "prop1"
        };

        // Act
        var result = PropertyTraceMap.ToEntity(propertyTraceModel);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be(string.Empty);
        result.Name.Should().Be("Test");
    }

    [Test]
    public void ToEntity_WithMinimalData_ShouldMapToEntity()
    {
        // Arrange
        var propertyTraceModel = new PropertyTraceModel
        {
            IdPropertyTrace = "trace1",
            DateSale = DateTime.MinValue,
            Name = "",
            Value = 0m,
            Tax = 0m,
            PropertyId = "prop1"
        };

        // Act
        var result = PropertyTraceMap.ToEntity(propertyTraceModel);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().Be("trace1");
        result.Value.Should().Be(0m);
    }

    [Test]
    public void CreateToModel_WithValidCreatePropertyTrace_ShouldMapToModel()
    {
        // Arrange
        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        // Act
        var result = PropertyTraceMap.CreateToModel(createPropertyTrace);

        // Assert
        result.Should().NotBeNull();
        result.IdPropertyTrace.Should().BeNull();
        result.DateSale.Should().Be(new DateTime(2025, 10, 9));
        result.Name.Should().Be("Armando Hernandez");
        result.Value.Should().Be(250000000m);
        result.Tax.Should().Be(2500m);
        result.PropertyId.Should().Be("XDF123");
    }

    [Test]
    public void CreateToModel_WithMinimalData_ShouldMapToModel()
    {
        // Arrange
        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Test",
            DateSale = DateTime.Now,
            Value = 0m,
            Tax = 0m,
            IdProperty = "prop1"
        };

        // Act
        var result = PropertyTraceMap.CreateToModel(createPropertyTrace);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test");
        result.PropertyId.Should().Be("prop1");
    }
}
