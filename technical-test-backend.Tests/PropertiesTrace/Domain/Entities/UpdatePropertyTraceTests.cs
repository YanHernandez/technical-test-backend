using FluentAssertions;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.PropertiesTrace.Domain.Entities;

[TestFixture]
public class UpdatePropertyTraceTests
{
    [Test]
    public void UpdatePropertyTrace_ShouldInitializeAllProperties()
    {
        // Arrange & Act
        var updatePropertyTrace = new UpdatePropertyTrace
        {
            Name = "Updated Name",
            DateSale = new DateTime(2025, 12, 31),
            Value = 300000000m,
            Tax = 3000m,
            IdProperty = "ABC456"
        };

        // Assert
        updatePropertyTrace.Name.Should().Be("Updated Name");
        updatePropertyTrace.DateSale.Should().Be(new DateTime(2025, 12, 31));
        updatePropertyTrace.Value.Should().Be(300000000m);
        updatePropertyTrace.Tax.Should().Be(3000m);
        updatePropertyTrace.IdProperty.Should().Be("ABC456");
    }

    [Test]
    public void UpdatePropertyTrace_ShouldAllowNullValues()
    {
        // Arrange & Act
        var updatePropertyTrace = new UpdatePropertyTrace();

        // Assert
        updatePropertyTrace.Name.Should().BeNull();
        updatePropertyTrace.IdProperty.Should().BeNull();
        updatePropertyTrace.DateSale.Should().Be(default(DateTime));
        updatePropertyTrace.Value.Should().Be(0m);
        updatePropertyTrace.Tax.Should().Be(0m);
    }
}
