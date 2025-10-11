using FluentAssertions;
using Module.Properties;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.PropertiesTrace.Domain.Entities;

[TestFixture]
public class PropertyTraceTests
{
    [Test]
    public void PropertyTrace_Constructor_ShouldInitializeAllProperties()
    {
        // Arrange
        var idPropertyTrace = "trace123";
        var dateSale = new DateTime(2025, 10, 9);
        var name = "Armando Hernandez";
        var value = 250000000m;
        var tax = 2500m;

        // Act
        var propertyTrace = new PropertyTrace(idPropertyTrace, dateSale, name, value, tax);

        // Assert
        propertyTrace.IdPropertyTrace.Should().Be(idPropertyTrace);
        propertyTrace.DateSale.Should().Be(dateSale);
        propertyTrace.Name.Should().Be(name);
        propertyTrace.Value.Should().Be(value);
        propertyTrace.Tax.Should().Be(tax);
        propertyTrace.Property.Should().BeNull();
    }

    [Test]
    public void PropertyTrace_Constructor_ShouldHandleMinimalValues()
    {
        // Arrange
        var idPropertyTrace = "";
        var dateSale = DateTime.MinValue;
        var name = "";
        var value = 0m;
        var tax = 0m;

        // Act
        var propertyTrace = new PropertyTrace(idPropertyTrace, dateSale, name, value, tax);

        // Assert
        propertyTrace.IdPropertyTrace.Should().Be(idPropertyTrace);
        propertyTrace.DateSale.Should().Be(dateSale);
        propertyTrace.Name.Should().Be(name);
        propertyTrace.Value.Should().Be(value);
        propertyTrace.Tax.Should().Be(tax);
    }

    [Test]
    public void PropertyTrace_Property_ShouldBeSettable()
    {
        // Arrange
        var propertyTrace = new PropertyTrace("trace123", DateTime.Now, "Name", 100000m, 1000m);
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
            null!
        );

        // Act
        propertyTrace.Property = property;

        // Assert
        propertyTrace.Property.Should().NotBeNull();
        propertyTrace.Property.IdProperty.Should().Be("prop123");
    }
}
