using FluentAssertions;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.PropertiesTrace.Domain.Entities;

[TestFixture]
public class CreatePropertyTraceTests
{
    [Test]
    public void CreatePropertyTrace_ShouldInitializeAllProperties()
    {
        // Arrange & Act
        var createPropertyTrace = new CreatePropertyTrace
        {
            Name = "Armando Hernandez",
            DateSale = new DateTime(2025, 10, 9),
            Value = 250000000m,
            Tax = 2500m,
            IdProperty = "XDF123"
        };

        // Assert
        createPropertyTrace.Name.Should().Be("Armando Hernandez");
        createPropertyTrace.DateSale.Should().Be(new DateTime(2025, 10, 9));
        createPropertyTrace.Value.Should().Be(250000000m);
        createPropertyTrace.Tax.Should().Be(2500m);
        createPropertyTrace.IdProperty.Should().Be("XDF123");
    }

    [Test]
    public void CreatePropertyTrace_ShouldAllowNullValues()
    {
        // Arrange & Act
        var createPropertyTrace = new CreatePropertyTrace();

        // Assert
        createPropertyTrace.Name.Should().BeNull();
        createPropertyTrace.IdProperty.Should().BeNull();
        createPropertyTrace.DateSale.Should().Be(default(DateTime));
        createPropertyTrace.Value.Should().Be(0m);
        createPropertyTrace.Tax.Should().Be(0m);
    }
}
