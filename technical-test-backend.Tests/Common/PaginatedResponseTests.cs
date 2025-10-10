using FluentAssertions;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Common;

[TestFixture]
public class PaginatedResponseTests
{
    [Test]
    public void Constructor_WithParameters_ShouldInitializeCorrectly()
    {
        // Arrange
        var items = new List<string> { "Item1", "Item2", "Item3" };
        var totalCount = 50L;
        var pageNumber = 2;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<string>(items, totalCount, pageNumber, pageSize);

        // Assert
        response.Items.Should().BeEquivalentTo(items);
        response.TotalCount.Should().Be(totalCount);
        response.PageNumber.Should().Be(pageNumber);
        response.PageSize.Should().Be(pageSize);
    }

    [Test]
    public void DefaultConstructor_ShouldInitializeEmptyList()
    {
        // Arrange & Act
        var response = new PaginatedResponse<int>();

        // Assert
        response.Items.Should().NotBeNull();
        response.Items.Should().BeEmpty();
        response.TotalCount.Should().Be(0);
        response.PageNumber.Should().Be(0);
        response.PageSize.Should().Be(0);
    }

    [Test]
    public void TotalPages_WithExactDivision_ShouldCalculateCorrectly()
    {
        // Arrange
        var items = new List<int>();
        var totalCount = 100L;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, totalCount, 1, pageSize);

        // Assert
        response.TotalPages.Should().Be(10);
    }

    [Test]
    public void TotalPages_WithRemainder_ShouldRoundUp()
    {
        // Arrange
        var items = new List<int>();
        var totalCount = 95L;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, totalCount, 1, pageSize);

        // Assert
        response.TotalPages.Should().Be(10);
    }

    [Test]
    public void TotalPages_WithZeroItems_ShouldReturnZero()
    {
        // Arrange
        var items = new List<int>();
        var totalCount = 0L;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, totalCount, 1, pageSize);

        // Assert
        response.TotalPages.Should().Be(0);
    }

    [Test]
    public void HasPreviousPage_OnFirstPage_ShouldBeFalse()
    {
        // Arrange
        var items = new List<int>();
        var pageNumber = 1;

        // Act
        var response = new PaginatedResponse<int>(items, 100, pageNumber, 10);

        // Assert
        response.HasPreviousPage.Should().BeFalse();
    }

    [Test]
    public void HasPreviousPage_OnSecondPage_ShouldBeTrue()
    {
        // Arrange
        var items = new List<int>();
        var pageNumber = 2;

        // Act
        var response = new PaginatedResponse<int>(items, 100, pageNumber, 10);

        // Assert
        response.HasPreviousPage.Should().BeTrue();
    }

    [Test]
    public void HasNextPage_OnLastPage_ShouldBeFalse()
    {
        // Arrange
        var items = new List<int>();
        var totalCount = 100L;
        var pageNumber = 10;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, totalCount, pageNumber, pageSize);

        // Assert
        response.HasNextPage.Should().BeFalse();
    }

    [Test]
    public void HasNextPage_OnFirstPage_ShouldBeTrue()
    {
        // Arrange
        var items = new List<int>();
        var totalCount = 100L;
        var pageNumber = 1;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, totalCount, pageNumber, pageSize);

        // Assert
        response.HasNextPage.Should().BeTrue();
    }

    [Test]
    public void HasNextPage_OnMiddlePage_ShouldBeTrue()
    {
        // Arrange
        var items = new List<int>();
        var totalCount = 100L;
        var pageNumber = 5;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, totalCount, pageNumber, pageSize);

        // Assert
        response.HasNextPage.Should().BeTrue();
    }

    [Test]
    public void PaginatedResponse_WithComplexType_ShouldWorkCorrectly()
    {
        // Arrange
        var items = new List<TestModel>
        {
            new TestModel { Id = 1, Name = "Test1" },
            new TestModel { Id = 2, Name = "Test2" }
        };
        var totalCount = 50L;
        var pageNumber = 3;
        var pageSize = 20;

        // Act
        var response = new PaginatedResponse<TestModel>(items, totalCount, pageNumber, pageSize);

        // Assert
        response.Items.Should().HaveCount(2);
        response.Items[0].Name.Should().Be("Test1");
        response.TotalPages.Should().Be(3);
        response.HasPreviousPage.Should().BeTrue();
        response.HasNextPage.Should().BeFalse();
    }

    private class TestModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
