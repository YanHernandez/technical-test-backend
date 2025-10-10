using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Module.Images;
using Module.Properties;
using MongoDB.Driver;
using Moq;

namespace technical_test_backend.Tests.Images.Infrastructure;

[TestFixture]
public class ImageMongoServiceTests
{
    private Mock<IMongoCollection<ImageModel>> _mockImagesCollection = null!;
    private Mock<BuketSaveUseCase> _mockBuketSaveUseCase = null!;
    private ImageMongoService _service = null!;

    [SetUp]
    public void SetUp()
    {
        // Mock de MongoDB collection
        _mockImagesCollection = new Mock<IMongoCollection<ImageModel>>();

        // Mock del BuketSaveUseCase
        var _mockBuketGateway = new Mock<BuketGateway>();
        _mockBuketSaveUseCase = new Mock<BuketSaveUseCase>(_mockBuketGateway.Object);
    }

    [Test]
    public void Constructor_ShouldInitializeImagesCollection_WhenCalledWithSettings()
    {
        // Arrange
        var mockOptions = new Mock<IOptions<StoreDatabaseSettings>>();
        var settings = new StoreDatabaseSettings
        {
            ConnectionString = "mongodb://localhost:27017",
            DatabaseName = "TestDatabase",
            ImageCollectionName = "TestImages"
        };
        mockOptions.Setup(x => x.Value).Returns(settings);

        var mockBuketGateway = new Mock<BuketGateway>();
        var mockBuketSaveUseCase = new Mock<BuketSaveUseCase>(mockBuketGateway.Object);

        // Act
        var service = new ImageMongoService(mockOptions.Object, mockBuketSaveUseCase.Object);

        // Assert
        service.Should().NotBeNull();
        service._imagesCollection.Should().NotBeNull();
    }

    [Test]
    public async Task Delete_ShouldCallDeleteOneAsync_WithCorrectFilter()
    {
        // Arrange
        var idImage = "507f1f77bcf86cd799439011";
        
        _mockImagesCollection.Setup(x => x.DeleteOneAsync(
            It.IsAny<FilterDefinition<ImageModel>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DeleteResult.Acknowledged(1));

        _service = new ImageMongoService(_mockImagesCollection.Object, _mockBuketSaveUseCase.Object);

        // Act
        await _service.Delete(idImage);

        // Assert
        _mockImagesCollection.Verify(x => x.DeleteOneAsync(
            It.IsAny<FilterDefinition<ImageModel>>(),
            It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    [Test]
    public async Task Get_ShouldCallFind_WithCorrectFilter_AndReturnImage()
    {
        // Arrange
        var idImage = "507f1f77bcf86cd799439011";
        var imageModel = new ImageModel
        {
            IdImage = idImage,
            File = "https://example.com/image.jpg",
            Enabled = true
        };

        var mockCursor = new Mock<IAsyncCursor<ImageModel>>();
        mockCursor.Setup(x => x.Current).Returns(new List<ImageModel> { imageModel });
        mockCursor.SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursor.SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        _mockImagesCollection.Setup(x => x.FindAsync(
            It.IsAny<FilterDefinition<ImageModel>>(),
            It.IsAny<FindOptions<ImageModel, ImageModel>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        _service = new ImageMongoService(_mockImagesCollection.Object, _mockBuketSaveUseCase.Object);

        // Act
        var result = await _service.Get(idImage);

        // Assert
        _mockImagesCollection.Verify(x => x.FindAsync(
            It.IsAny<FilterDefinition<ImageModel>>(),
            It.IsAny<FindOptions<ImageModel, ImageModel>>(),
            It.IsAny<CancellationToken>()), 
            Times.Once);

        result.Should().NotBeNull();
        result.IdImage.Should().Be(idImage);
        result.File.Should().Be("https://example.com/image.jpg");
        result.Enabled.Should().BeTrue();
    }

    [Test]
    public async Task Save_ShouldCallBuketSaveUseCase_AndInsertOneAsync_AndReturnImage()
    {
        // Arrange
        var mockFormFile = new Mock<IFormFile>();
        mockFormFile.Setup(x => x.FileName).Returns("test.jpg");
        mockFormFile.Setup(x => x.Length).Returns(1024);

        var expectedUrl = "https://bucket.example.com/test.jpg";
        
        _mockBuketSaveUseCase.Setup(x => x.Invoke(It.IsAny<IFormFile>()))
            .ReturnsAsync(expectedUrl);

        _mockImagesCollection.Setup(x => x.InsertOneAsync(
            It.IsAny<ImageModel>(),
            It.IsAny<InsertOneOptions>(),
            It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _service = new ImageMongoService(_mockImagesCollection.Object, _mockBuketSaveUseCase.Object);

        // Act
        var result = await _service.Save(mockFormFile.Object);

        // Assert
        _mockBuketSaveUseCase.Verify(x => x.Invoke(mockFormFile.Object), Times.Once);
        
        _mockImagesCollection.Verify(x => x.InsertOneAsync(
            It.Is<ImageModel>(img => img.File == expectedUrl && img.Enabled == true),
            It.IsAny<InsertOneOptions>(),
            It.IsAny<CancellationToken>()), 
            Times.Once);

        result.Should().NotBeNull();
        result.File.Should().Be(expectedUrl);
        result.Enabled.Should().BeTrue();
    }
}
