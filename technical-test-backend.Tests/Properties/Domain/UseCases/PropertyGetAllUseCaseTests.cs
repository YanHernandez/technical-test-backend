using FluentAssertions;
using Module.Images;
using Module.Properties;
using Moq;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Properties.Domain.UseCases;

[TestFixture]
public class PropertyGetAllUseCaseTests
{
    private Mock<PropertyGateway> _propertyGatewayMock = null!;
    private PropertyGetAllUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyGatewayMock = new Mock<PropertyGateway>();
        _useCase = new PropertyGetAllUseCase(_propertyGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithFilter_ShouldReturnPaginatedResponse()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = "Test",
            Address = null,
            MinPrice = 50000,
            MaxPrice = 150000,
            MinYear = 2020,
            MaxYear = 2024,
            CodeInternal = null,
            PageNumber = 1,
            PageSize = 10,
            Skip = 0,
            SortBy = "Name",
            SortDirection = "asc",
        };

        var properties = new List<Property>
        {
            new Property(
                "507f1f77bcf86cd799439011",
                "Test Property",
                "123 Test St",
                100000,
                "PROP001",
                2023,
                new Owner(
                    "owner1",
                    "Owner 1",
                    "Owner Address",
                    new Image("img1", "owner.jpg", true),
                    DateTime.Now
                ),
                new Image("img2", "prop.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 1, 1, 10);

        _propertyGatewayMock.Setup(x => x.GetAll(filter)).ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(1);

        _propertyGatewayMock.Verify(x => x.GetAll(filter), Times.Once);
    }

    [Test]
    public async Task Invoke_WithEmptyResults_ShouldReturnEmptyPaginatedResponse()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = "NonExistent",
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            MinYear = null,
            MaxYear = null,
            CodeInternal = null,
            PageNumber = 1,
            PageSize = 10,
            Skip = 0,
            SortBy = null,
            SortDirection = "asc",
        };

        var expectedResponse = new PaginatedResponse<Property>(new List<Property>(), 0, 1, 10);

        _propertyGatewayMock.Setup(x => x.GetAll(filter)).ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);

        _propertyGatewayMock.Verify(x => x.GetAll(filter), Times.Once);
    }

    [Test]
    public async Task Invoke_WithPriceRangeFilter_ShouldPassCorrectFilter()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = 100000,
            MaxPrice = 500000,
            MinYear = null,
            MaxYear = null,
            CodeInternal = null,
            PageNumber = 1,
            PageSize = 20,
            Skip = 0,
            SortBy = "Price",
            SortDirection = "desc",
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Property 1",
                "Address 1",
                150000,
                "CODE1",
                2023,
                new Owner("o1", "Owner 1", "OA1", new Image("i1", "o1.jpg", true), DateTime.Now),
                new Image("i2", "p1.jpg", true)
            ),
            new Property(
                "id2",
                "Property 2",
                "Address 2",
                250000,
                "CODE2",
                2024,
                new Owner("o2", "Owner 2", "OA2", new Image("i3", "o2.jpg", true), DateTime.Now),
                new Image("i4", "p2.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 2, 1, 20);

        _propertyGatewayMock
            .Setup(x =>
                x.GetAll(It.Is<PropertyFilter>(f => f.MinPrice == 100000 && f.MaxPrice == 500000))
            )
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Items.Should().HaveCount(2);
        _propertyGatewayMock.Verify(x => x.GetAll(It.IsAny<PropertyFilter>()), Times.Once);
    }

    [Test]
    public async Task Invoke_WithYearRangeFilter_ShouldPassCorrectFilter()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            MinYear = 2020,
            MaxYear = 2023,
            CodeInternal = null,
            PageNumber = 1,
            PageSize = 10,
            Skip = 0,
            SortBy = "Year",
            SortDirection = "asc",
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Property",
                "Address",
                100000,
                "CODE",
                2021,
                new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
                new Image("i2", "p.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 1, 1, 10);

        _propertyGatewayMock
            .Setup(x =>
                x.GetAll(It.Is<PropertyFilter>(f => f.MinYear == 2020 && f.MaxYear == 2023))
            )
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].Year.Should().Be(2021);
    }

    [Test]
    public async Task Invoke_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            MinYear = null,
            MaxYear = null,
            CodeInternal = null,
            PageNumber = 2,
            PageSize = 5,
            Skip = 5,
            SortBy = null,
            SortDirection = "asc",
        };

        var properties = new List<Property>
        {
            new Property(
                "id6",
                "Property 6",
                "Address 6",
                100000,
                "CODE6",
                2023,
                new Owner("o6", "Owner 6", "OA6", new Image("i11", "o6.jpg", true), DateTime.Now),
                new Image("i12", "p6.jpg", true)
            ),
            new Property(
                "id7",
                "Property 7",
                "Address 7",
                100000,
                "CODE7",
                2023,
                new Owner("o7", "Owner 7", "OA7", new Image("i13", "o7.jpg", true), DateTime.Now),
                new Image("i14", "p7.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 12, 2, 5);

        _propertyGatewayMock.Setup(x => x.GetAll(filter)).ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().Be(12);
        result.TotalPages.Should().Be(3);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeTrue();
    }

    [Test]
    public async Task Invoke_WithCodeInternalFilter_ShouldPassCorrectFilter()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            MinYear = null,
            MaxYear = null,
            CodeInternal = "PROP001",
            PageNumber = 1,
            PageSize = 10,
            Skip = 0,
            SortBy = null,
            SortDirection = "asc",
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Property",
                "Address",
                100000,
                "PROP001",
                2023,
                new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
                new Image("i2", "p.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 1, 1, 10);

        _propertyGatewayMock
            .Setup(x => x.GetAll(It.Is<PropertyFilter>(f => f.CodeInternal == "PROP001")))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].CodeInternal.Should().Be("PROP001");
    }

    [Test]
    public async Task Invoke_WithAddressFilter_ShouldPassCorrectFilter()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = "Beach",
            MinPrice = null,
            MaxPrice = null,
            MinYear = null,
            MaxYear = null,
            CodeInternal = null,
            PageNumber = 1,
            PageSize = 10,
            Skip = 0,
            SortBy = null,
            SortDirection = "asc",
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Beach House",
                "123 Beach Rd",
                300000,
                "CODE1",
                2023,
                new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
                new Image("i2", "p.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 1, 1, 10);

        _propertyGatewayMock
            .Setup(x => x.GetAll(It.Is<PropertyFilter>(f => f.Address == "Beach")))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].Address.Should().Contain("Beach");
    }

    [Test]
    public async Task Invoke_WithDescendingSortDirection_ShouldPassCorrectFilter()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            MinYear = null,
            MaxYear = null,
            CodeInternal = null,
            PageNumber = 1,
            PageSize = 10,
            Skip = 0,
            SortBy = "Price",
            SortDirection = "desc",
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Expensive",
                "Address",
                500000,
                "CODE1",
                2023,
                new Owner("o1", "Owner", "OA", new Image("i1", "o.jpg", true), DateTime.Now),
                new Image("i2", "p.jpg", true)
            ),
            new Property(
                "id2",
                "Cheap",
                "Address",
                100000,
                "CODE2",
                2023,
                new Owner("o2", "Owner", "OA", new Image("i3", "o.jpg", true), DateTime.Now),
                new Image("i4", "p.jpg", true)
            ),
        };

        var expectedResponse = new PaginatedResponse<Property>(properties, 2, 1, 10);

        _propertyGatewayMock
            .Setup(x => x.GetAll(It.Is<PropertyFilter>(f => f.SortDirection == "desc")))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(filter);

        // Assert
        result.Items.Should().HaveCount(2);
        result.Items[0].Price.Should().BeGreaterThan(result.Items[1].Price);
    }
}
