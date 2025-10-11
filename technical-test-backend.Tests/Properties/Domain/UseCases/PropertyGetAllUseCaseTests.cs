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
            PageNumber = 1,
            PageSize = 10,
        };

        var properties = new List<Property>
        {
            new Property(
                "507f1f77bcf86cd799439011",
                "Test Property",
                "123 Test St",
                100000,
                "Description of the property",
                "PROP001",
                2023,
                1200,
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
            PageNumber = 1,
            PageSize = 10,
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
            PageNumber = 1,
            PageSize = 20,
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Property 1",
                "Address 1",
                150000,
                "Description 1",
                "CODE1",
                2023,
                200,
                new Owner("o1", "Owner 1", "OA1", new Image("i1", "o1.jpg", true), DateTime.Now),
                new Image("i2", "p1.jpg", true)
            ),
            new Property(
                "id2",
                "Property 2",
                "Address 2",
                250000,
                "Description 1",
                "CODE1",
                2023,
                200,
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
    public async Task Invoke_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = null,
            MinPrice = null,
            MaxPrice = null,
            PageNumber = 2,
            PageSize = 5,
        };

        var properties = new List<Property>
        {
            new Property(
                "id6",
                "Property 6",
                "Address 6",
                100000,
                "Description",
                "CODE6",
                2023,
                200,
                new Owner("o6", "Owner 6", "OA6", new Image("i11", "o6.jpg", true), DateTime.Now),
                new Image("i12", "p6.jpg", true)
            ),
            new Property(
                "id7",
                "Property 7",
                "Address 7",
                100000,
                "Description",
                "CODE7",
                2023,
                200,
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
    public async Task Invoke_WithAddressFilter_ShouldPassCorrectFilter()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = null,
            Address = "Beach",
            MinPrice = null,
            MaxPrice = null,
            PageNumber = 1,
            PageSize = 10,
        };

        var properties = new List<Property>
        {
            new Property(
                "id1",
                "Beach House",
                "123 Beach Rd",
                300000,
                "Description",
                "CODE1",
                2023,
                200,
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
}
