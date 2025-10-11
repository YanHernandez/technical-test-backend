using FluentAssertions;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Common;

[TestFixture]
public class PaginationRequestTests
{
    [Test]
    public void DefaultConstructor_ShouldSetDefaultValues()
    {
        // Arrange & Act
        var request = new PaginationRequest();

        // Assert
        request.PageNumber.Should().Be(1);
        request.PageSize.Should().Be(10);
    }

    [Test]
    public void Validate_WithPageNumberZero_ShouldSetToOne()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = 0, PageSize = 10 };

        // Act
        request.Validate();

        // Assert
        request.PageNumber.Should().Be(1);
    }

    [Test]
    public void Validate_WithNegativePageNumber_ShouldSetToOne()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = -5, PageSize = 10 };

        // Act
        request.Validate();

        // Assert
        request.PageNumber.Should().Be(1);
    }

    [Test]
    public void Validate_WithPageSizeZero_ShouldSetToTen()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = 1, PageSize = 0 };

        // Act
        request.Validate();

        // Assert
        request.PageSize.Should().Be(10);
    }

    [Test]
    public void Validate_WithNegativePageSize_ShouldSetToTen()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = 1, PageSize = -10 };

        // Act
        request.Validate();

        // Assert
        request.PageSize.Should().Be(10);
    }

    [Test]
    public void Validate_WithPageSizeGreaterThan100_ShouldSetTo100()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = 1, PageSize = 150 };

        // Act
        request.Validate();

        // Assert
        request.PageSize.Should().Be(100);
    }

    [Test]
    public void Validate_WithValidValues_ShouldNotChange()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = 5, PageSize = 50 };

        // Act
        request.Validate();

        // Assert
        request.PageNumber.Should().Be(5);
        request.PageSize.Should().Be(50);
    }

    [Test]
    public void Validate_WithPageSize100_ShouldRemainUnchanged()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = 1, PageSize = 100 };

        // Act
        request.Validate();

        // Assert
        request.PageSize.Should().Be(100);
    }

    [Test]
    public void Validate_WithMultipleInvalidValues_ShouldCorrectAll()
    {
        // Arrange
        var request = new PaginationRequest { PageNumber = -1, PageSize = 200 };

        // Act
        request.Validate();

        // Assert
        request.PageNumber.Should().Be(1);
        request.PageSize.Should().Be(100);
    }

    [Test]
    public void Properties_CanBeSetAndRetrieved()
    {
        // Arrange & Act
        var request = new PaginationRequest { PageNumber = 3, PageSize = 25 };

        // Assert
        request.PageNumber.Should().Be(3);
        request.PageSize.Should().Be(25);
    }
}
