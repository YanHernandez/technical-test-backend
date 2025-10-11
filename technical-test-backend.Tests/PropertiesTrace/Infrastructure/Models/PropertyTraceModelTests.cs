using FluentAssertions;
using Module.Properties;
using Module.PropertiesTrace;
using System.ComponentModel.DataAnnotations;

namespace technical_test_backend.Tests.PropertiesTrace.Infrastructure.Models;

[TestFixture]
public class PropertyTraceModelTests
{
    [Test]
    public void PropertyTraceModel_ShouldInitializeAllProperties()
    {
        // Arrange & Act
        var model = new PropertyTraceModel
        {
            IdPropertyTrace = "trace123",
            DateSale = new DateTime(2025, 10, 9),
            Name = "Armando Hernandez",
            Value = 250000000m,
            Tax = 2500m,
            PropertyId = "prop123"
        };

        // Assert
        model.IdPropertyTrace.Should().Be("trace123");
        model.DateSale.Should().Be(new DateTime(2025, 10, 9));
        model.Name.Should().Be("Armando Hernandez");
        model.Value.Should().Be(250000000m);
        model.Tax.Should().Be(2500m);
        model.PropertyId.Should().Be("prop123");
        model.Property.Should().BeNull();
    }

    [Test]
    public void PropertyTraceModel_WithNullId_ShouldBeValid()
    {
        // Arrange & Act
        var model = new PropertyTraceModel
        {
            IdPropertyTrace = null,
            DateSale = new DateTime(2025, 10, 9),
            Name = "Test",
            Value = 100000m,
            Tax = 1000m,
            PropertyId = "prop1"
        };

        // Assert
        model.IdPropertyTrace.Should().BeNull();
    }

    [Test]
    public void PropertyTraceModel_Property_ShouldBeSettable()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            IdPropertyTrace = "trace123",
            DateSale = DateTime.Now,
            Name = "Test",
            Value = 100000m,
            Tax = 1000m,
            PropertyId = "prop123"
        };

        var propertyModel = new PropertyModel
        {
            IdProperty = "prop123",
            Name = "Test Property",
            Address = "123 Test St",
            Price = 100000m,
            CodeInternal = "CODE001",
            Description = "Description",
            Year = 2023,
            SqFt = 200m
        };

        // Act
        model.Property = propertyModel;

        // Assert
        model.Property.Should().NotBeNull();
        model.Property.IdProperty.Should().Be("prop123");
    }

    [Test]
    public void PropertyTraceModel_Validation_WithValidData_ShouldPass()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = "Armando Hernandez",
            Value = 250000000m,
            Tax = 50m,
            PropertyId = "prop123"
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeTrue();
        validationResults.Should().BeEmpty();
    }

    [Test]
    public void PropertyTraceModel_Validation_WithMissingName_ShouldFail()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = null!,
            Value = 250000000m,
            Tax = 50m,
            PropertyId = "prop123"
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle(r => r.ErrorMessage == "Name is required");
    }

    [Test]
    public void PropertyTraceModel_Validation_WithNameTooLong_ShouldFail()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = new string('A', 101),
            Value = 250000000m,
            Tax = 50m,
            PropertyId = "prop123"
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle(r => r.ErrorMessage == "Name cannot be longer than 100 characters");
    }

    [Test]
    public void PropertyTraceModel_Validation_WithNegativeValue_ShouldFail()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = "Test",
            Value = -100m,
            Tax = 50m,
            PropertyId = "prop123"
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle(r => r.ErrorMessage == "Value must be greater than or equal to 0");
    }

    [Test]
    public void PropertyTraceModel_Validation_WithTaxAbove100_ShouldFail()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = "Test",
            Value = 100000m,
            Tax = 101m,
            PropertyId = "prop123"
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle(r => r.ErrorMessage == "Tax must be between 0 and 100");
    }

    [Test]
    public void PropertyTraceModel_Validation_WithTaxBelowZero_ShouldFail()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = "Test",
            Value = 100000m,
            Tax = -1m,
            PropertyId = "prop123"
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle(r => r.ErrorMessage == "Tax must be between 0 and 100");
    }

    [Test]
    public void PropertyTraceModel_Validation_WithMissingPropertyId_ShouldFail()
    {
        // Arrange
        var model = new PropertyTraceModel
        {
            DateSale = new DateTime(2025, 10, 9),
            Name = "Test",
            Value = 100000m,
            Tax = 50m,
            PropertyId = null!
        };

        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        // Assert
        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle(r => r.ErrorMessage == "Property ID is required");
    }
}
