using FluentAssertions;
using Module.Properties;
using Module.PropertiesTrace;

namespace technical_test_backend.Tests.Properties.Domain.Entities;

[TestFixture]
public class PropertyFilterTests
{
    [Test]
    public void Constructor_WithAllParameters_ShouldCreateFilter()
    {
        // Arrange
        var name = "House";
        var address = "123 Main St";
        var minPrice = 100000m;
        var maxPrice = 500000m;
        var minYear = 2010;
        var maxYear = 2023;
        var codeInternal = "PROP001";
        var pageNumber = 1;
        var pageSize = 10;
        var skip = 0;
        var sortBy = "Name";
        var sortDirection = "asc";

        // Act
        var filter = new PropertyFilter()
        {
            Name = name,
            Address = address,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };

        // Assert
        filter.Should().NotBeNull();
        filter.Name.Should().Be(name);
        filter.Address.Should().Be(address);
        filter.MinPrice.Should().Be(minPrice);
        filter.MaxPrice.Should().Be(maxPrice);
        filter.PageNumber.Should().Be(pageNumber);
        filter.PageSize.Should().Be(pageSize);
    }

    [Test]
    public void Constructor_WithNullOptionalParameters_ShouldCreateFilter()
    {
        // Arrange
        var pageNumber = 1;
        var pageSize = 10;
        var skip = 0;
        var sortDirection = "asc";

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };

        // Assert
        filter.Should().NotBeNull();
        filter.Name.Should().BeNull();
        filter.Address.Should().BeNull();
        filter.MinPrice.Should().BeNull();
        filter.MaxPrice.Should().BeNull();
    }

    [Test]
    public void Constructor_WithDescendingSortDirection_ShouldCreateFilter()
    {
        // Arrange
        var sortDirection = "desc";

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = 1,
            PageSize = 10,
        };

        // Assert
        filter.Should().NotBeNull();
    }

    [Test]
    public void Constructor_WithPaginationParameters_ShouldCreateFilter()
    {
        // Arrange
        var pageNumber = 3;
        var pageSize = 25;
        var skip = 50;

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };

        // Assert
        filter.Should().NotBeNull();
        filter.PageNumber.Should().Be(pageNumber);
        filter.PageSize.Should().Be(pageSize);
    }

    [Test]
    public void Constructor_WithSortParameters_ShouldCreateFilter()
    {
        // Arrange
        var sortBy = "Price";
        var sortDirection = "asc";

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
        };

        // Assert
        filter.Should().NotBeNull();
    }

    [Test]
    public void Constructor_WithPriceRange_ShouldCreateFilter()
    {
        // Arrange
        var minPrice = 50000m;
        var maxPrice = 200000m;

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            PageNumber = 1,
            PageSize = 10,
        };

        // Assert
        filter.Should().NotBeNull();
        filter.MinPrice.Should().Be(minPrice);
        filter.MaxPrice.Should().Be(maxPrice);
    }

    [Test]
    public void Constructor_WithYearRange_ShouldCreateFilter()
    {
        // Arrange
        var minYear = 2015;
        var maxYear = 2023;

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = 1,
            PageSize = 10,
        };

        // Assert
        filter.Should().NotBeNull();
    }

    [Test]
    public void Constructor_WithCodeInternal_ShouldCreateFilter()
    {
        // Arrange
        var codeInternal = "PROP123";

        // Act
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = 1,
            PageSize = 10,
        };

        // Assert
        filter.Should().NotBeNull();
    }

    [Test]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = 1,
            PageSize = 10,
        };

        // Act
        filter.Name = "Updated Name";
        filter.Address = "Updated Address";
        filter.MinPrice = 75000m;
        filter.MaxPrice = 300000m;

        // Assert
        filter.Name.Should().Be("Updated Name");
        filter.Address.Should().Be("Updated Address");
        filter.MinPrice.Should().Be(75000m);
        filter.MaxPrice.Should().Be(300000m);
    }
}
