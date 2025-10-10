using FluentAssertions;
using Module.Images;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.Properties.Domain.Entities;

[TestFixture]
public class PropertyTraceTests
{
    [Test]
    public void Constructor_WithValidParameters_ShouldCreatePropertyTrace()
    {
        // Arrange
        var idPropertyTrace = "507f1f77bcf86cd799439011";
        var dateSale = DateTime.Now;
        var name = "Beautiful House";
        var value = 250000m;
        var tax = 10000m;

        // Act
        var property = new PropertyTrace(idPropertyTrace, dateSale, name, value, tax);

        // Assert
        property.Should().NotBeNull();
        property.IdPropertyTrace.Should().Be(idPropertyTrace);
        property.DateSale.Should().Be(dateSale);
        property.Name.Should().Be(name);
        property.Value.Should().Be(value);
        property.Tax.Should().Be(tax);
    }

    [Test]
    public void Constructor_WithDifferentData_ShouldCreatePropertyTrace()
    {
        // Arrange
        var idPropertyTrace = "507f1f77bcf86cd799439012";
        var dateSale = DateTime.Now;
        var name = "Modern Apartment";
        var value = 180000m;
        var tax = 5000m;

        // Act
        var property = new PropertyTrace(idPropertyTrace, dateSale, name, value, tax);

        // Assert
        property.Should().NotBeNull();
        property.IdPropertyTrace.Should().Be(idPropertyTrace);
        property.DateSale.Should().Be(dateSale);
        property.Name.Should().Be(name);
        property.Value.Should().Be(value);
        property.Tax.Should().Be(tax);
    }
}
