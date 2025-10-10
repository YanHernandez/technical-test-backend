using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Module.Images;
using Module.Properties;
using MongoDB.Driver;
using Moq;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.Properties.Infrastructure.Services;

[TestFixture]
public class PropertyMongoServiceTests
{
    private Mock<IMongoCollection<PropertyModel>> _mockPropertiesCollection = null!;
    private Mock<IMongoCollection<OwnerModel>> _mockOwnersCollection = null!;
    private Mock<ImageSaveUseCase> _mockImageSaveUseCase = null!;
    private Mock<ImageGetUseCase> _mockImageGetUseCase = null!;
    private Mock<ILogger<PropertyMongoService>> _mockLogger = null!;
    private PropertyMongoService _service = null!;

    [SetUp]
    public void SetUp()
    {
        // Mock de las colecciones de MongoDB
        _mockPropertiesCollection = new Mock<IMongoCollection<PropertyModel>>();
        _mockOwnersCollection = new Mock<IMongoCollection<OwnerModel>>();

        // Mock de los use cases de imagen
        var mockBuketGateway = new Mock<BuketGateway>();
        var mockBuketSaveUseCase = new Mock<BuketSaveUseCase>(mockBuketGateway.Object);
        var mockImageGateway = new Mock<ImageGateway>();

        _mockImageSaveUseCase = new Mock<ImageSaveUseCase>(mockImageGateway.Object);
        _mockImageGetUseCase = new Mock<ImageGetUseCase>(mockImageGateway.Object);

        // Mock del logger
        _mockLogger = new Mock<ILogger<PropertyMongoService>>();
    }

    [Test]
    public async Task Delete_ShouldCallFindAndDeleteOneAsync_WithCorrectId()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var propertyModel = new PropertyModel
        {
            IdProperty = propertyId,
            Name = "Test Property",
            Address = "123 Test St",
            Price = 100000,
            CodeInternal = "TEST001",
            Year = 2020,
            OwnerId = "owner123",
            ImageId = "image123",
            Owner = new OwnerModel
            {
                IdOwner = "owner123",
                Name = "Test Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now,
                ImageId = "ownerImage123",
                Photo = new ImageModel
                {
                    IdImage = "ownerImage123",
                    File = "https://example.com/owner.jpg",
                    Enabled = true,
                },
            },
            Image = new ImageModel
            {
                IdImage = "image123",
                File = "https://example.com/property.jpg",
                Enabled = true,
            },
        };

        var mockCursor = new Mock<IAsyncCursor<PropertyModel>>();
        mockCursor.Setup(x => x.Current).Returns(new List<PropertyModel> { propertyModel });
        mockCursor
            .SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursor
            .SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        _mockPropertiesCollection
            .Setup(x =>
                x.FindAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<FindOptions<PropertyModel, PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(mockCursor.Object);

        _mockPropertiesCollection
            .Setup(x =>
                x.DeleteOneAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new DeleteResult.Acknowledged(1));

        _service = new PropertyMongoService(
            _mockPropertiesCollection.Object,
            _mockOwnersCollection.Object,
            _mockImageSaveUseCase.Object,
            _mockImageGetUseCase.Object,
            _mockLogger.Object
        );

        // Act
        var result = await _service.Delete(propertyId);

        // Assert
        _mockPropertiesCollection.Verify(
            x =>
                x.FindAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<FindOptions<PropertyModel, PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        _mockPropertiesCollection.Verify(
            x =>
                x.DeleteOneAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyId);
    }

    [Test]
    public async Task Delete_WhenPropertyNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var propertyId = "nonexistent";

        var mockCursor = new Mock<IAsyncCursor<PropertyModel>>();
        mockCursor.Setup(x => x.Current).Returns(new List<PropertyModel>());
        mockCursor
            .SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursor
            .SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        _mockPropertiesCollection
            .Setup(x =>
                x.FindAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<FindOptions<PropertyModel, PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(mockCursor.Object);

        _service = new PropertyMongoService(
            _mockPropertiesCollection.Object,
            _mockOwnersCollection.Object,
            _mockImageSaveUseCase.Object,
            _mockImageGetUseCase.Object,
            _mockLogger.Object
        );

        // Act
        Func<Task> act = async () => await _service.Delete(propertyId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Property*");
    }

    [Test]
    public async Task Update_ShouldCallFindAndReplaceOneAsync_WithCorrectId()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var propertyModel = new PropertyModel
        {
            IdProperty = propertyId,
            Name = "Test Property",
            Address = "123 Test St",
            Price = 100000,
            CodeInternal = "TEST001",
            Year = 2020,
            OwnerId = "owner123",
            ImageId = "image123",
        };

        var updateDto = new UpdateProperty
        {
            Name = "Updated Property",
            Address = "456 New St",
            Price = 150000,
            Year = 2021,
        };

        var mockCursor = new Mock<IAsyncCursor<PropertyModel>>();
        mockCursor.Setup(x => x.Current).Returns(new List<PropertyModel> { propertyModel });
        mockCursor
            .SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursor
            .SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        _mockPropertiesCollection
            .Setup(x =>
                x.FindAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<FindOptions<PropertyModel, PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(mockCursor.Object);

        _mockPropertiesCollection
            .Setup(x =>
                x.ReplaceOneAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<PropertyModel>(),
                    It.IsAny<ReplaceOptions>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new ReplaceOneResult.Acknowledged(1, 1, null));

        _service = new PropertyMongoService(
            _mockPropertiesCollection.Object,
            _mockOwnersCollection.Object,
            _mockImageSaveUseCase.Object,
            _mockImageGetUseCase.Object,
            _mockLogger.Object
        );

        // Act
        await _service.Update(propertyId, updateDto);

        // Assert
        _mockPropertiesCollection.Verify(
            x =>
                x.FindAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<FindOptions<PropertyModel, PropertyModel>>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        _mockPropertiesCollection.Verify(
            x =>
                x.ReplaceOneAsync(
                    It.IsAny<FilterDefinition<PropertyModel>>(),
                    It.IsAny<PropertyModel>(),
                    It.IsAny<ReplaceOptions>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Test]
    public async Task Get_WithValidId_ShouldCallAggregate()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var propertyModel = new PropertyModel
        {
            IdProperty = propertyId,
            Name = "Test Property",
            Address = "123 Test St",
            Price = 100000,
            CodeInternal = "TEST001",
            Year = 2020,
            OwnerId = "507f1f77bcf86cd799439012",
            ImageId = "507f1f77bcf86cd799439013",
            Owner = new OwnerModel
            {
                IdOwner = "507f1f77bcf86cd799439012",
                Name = "Test Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now,
                ImageId = "507f1f77bcf86cd799439014",
                Photo = new ImageModel
                {
                    IdImage = "507f1f77bcf86cd799439014",
                    File = "https://example.com/owner.jpg",
                    Enabled = true,
                },
            },
            Image = new ImageModel
            {
                IdImage = "507f1f77bcf86cd799439013",
                File = "https://example.com/property.jpg",
                Enabled = true,
            },
        };

        var mockCursor = new Mock<IAsyncCursor<PropertyModel>>();
        mockCursor.Setup(x => x.Current).Returns(new List<PropertyModel> { propertyModel });
        mockCursor
            .SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursor
            .SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        _mockPropertiesCollection
            .Setup(x =>
                x.Aggregate(
                    It.IsAny<PipelineDefinition<PropertyModel, PropertyModel>>(),
                    It.IsAny<AggregateOptions>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(mockCursor.Object);

        _service = new PropertyMongoService(
            _mockPropertiesCollection.Object,
            _mockOwnersCollection.Object,
            _mockImageSaveUseCase.Object,
            _mockImageGetUseCase.Object,
            _mockLogger.Object
        );

        // Act
        var result = await _service.Get(propertyId);

        // Assert
        _mockPropertiesCollection.Verify(
            x =>
                x.Aggregate(
                    It.IsAny<PipelineDefinition<PropertyModel, PropertyModel>>(),
                    It.IsAny<AggregateOptions>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        result.Should().NotBeNull();
        result.IdProperty.Should().Be(propertyId);
    }

    [Test]
    public async Task Save_ShouldCallImageSaveAndInsertCollections()
    {
        // Arrange
        var mockOwnerPhoto = new Mock<IFormFile>();
        mockOwnerPhoto.Setup(x => x.FileName).Returns("owner.jpg");
        mockOwnerPhoto.Setup(x => x.Length).Returns(1024);

        var mockPropertyFile = new Mock<IFormFile>();
        mockPropertyFile.Setup(x => x.FileName).Returns("property.jpg");
        mockPropertyFile.Setup(x => x.Length).Returns(2048);

        var createPropertyDto = new CreateProperty
        {
            Name = "New Property",
            Address = "456 New St",
            Price = 200000,
            CodeInternal = "NEW001",
            Year = 2023,
            File = mockPropertyFile.Object,
            Owner = new CreateOwner
            {
                Name = "New Owner",
                Address = "Owner St",
                Birthday = DateTime.Now,
                Photo = mockOwnerPhoto.Object,
            },
        };

        var ownerImage = new Image(
            "507f1f77bcf86cd799439015",
            "https://bucket.com/owner.jpg",
            true
        );
        var propertyImage = new Image(
            "507f1f77bcf86cd799439016",
            "https://bucket.com/property.jpg",
            true
        );

        _mockImageSaveUseCase.Setup(x => x.Invoke(mockOwnerPhoto.Object)).ReturnsAsync(ownerImage);
        _mockImageSaveUseCase
            .Setup(x => x.Invoke(mockPropertyFile.Object))
            .ReturnsAsync(propertyImage);

        _mockOwnersCollection
            .Setup(x =>
                x.InsertOneAsync(
                    It.IsAny<OwnerModel>(),
                    It.IsAny<InsertOneOptions>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(Task.CompletedTask);

        _mockPropertiesCollection
            .Setup(x =>
                x.InsertOneAsync(
                    It.IsAny<PropertyModel>(),
                    It.IsAny<InsertOneOptions>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(Task.CompletedTask);

        _service = new PropertyMongoService(
            _mockPropertiesCollection.Object,
            _mockOwnersCollection.Object,
            _mockImageSaveUseCase.Object,
            _mockImageGetUseCase.Object,
            _mockLogger.Object
        );

        // Act
        var result = await _service.Save(createPropertyDto);

        // Assert
        _mockImageSaveUseCase.Verify(x => x.Invoke(It.IsAny<IFormFile>()), Times.Exactly(2));
        _mockOwnersCollection.Verify(
            x =>
                x.InsertOneAsync(
                    It.IsAny<OwnerModel>(),
                    It.IsAny<InsertOneOptions>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        _mockPropertiesCollection.Verify(
            x =>
                x.InsertOneAsync(
                    It.IsAny<PropertyModel>(),
                    It.IsAny<InsertOneOptions>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        // El ID se genera automáticamente por MongoDB al insertar
        // En el test solo verificamos que el método se ejecutó correctamente
    }

    [Test]
    public async Task GetAll_ShouldCallAggregate_AndReturnPaginatedResponse()
    {
        // Arrange
        var filter = new PropertyFilter()
        {
            Name = "Test",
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

        var propertyModel = new PropertyModel
        {
            IdProperty = "507f1f77bcf86cd799439011",
            Name = "Test Property",
            Address = "123 Test St",
            Price = 100000,
            CodeInternal = "TEST001",
            Year = 2020,
            OwnerId = "507f1f77bcf86cd799439012",
            ImageId = "507f1f77bcf86cd799439013",
            Owner = new OwnerModel
            {
                IdOwner = "507f1f77bcf86cd799439012",
                Name = "Test Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now,
                ImageId = "507f1f77bcf86cd799439014",
                Photo = new ImageModel
                {
                    IdImage = "507f1f77bcf86cd799439014",
                    File = "https://example.com/owner.jpg",
                    Enabled = true,
                },
            },
            Image = new ImageModel
            {
                IdImage = "507f1f77bcf86cd799439013",
                File = "https://example.com/property.jpg",
                Enabled = true,
            },
        };

        var mockCursorCount = new Mock<IAsyncCursor<MongoDB.Bson.BsonDocument>>();
        var countDoc = new MongoDB.Bson.BsonDocument { { "total", 1 } };
        mockCursorCount
            .Setup(x => x.Current)
            .Returns(new List<MongoDB.Bson.BsonDocument> { countDoc });
        mockCursorCount
            .SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursorCount
            .SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        var mockCursorData = new Mock<IAsyncCursor<PropertyModel>>();
        mockCursorData.Setup(x => x.Current).Returns(new List<PropertyModel> { propertyModel });
        mockCursorData
            .SetupSequence(x => x.MoveNext(It.IsAny<CancellationToken>()))
            .Returns(true)
            .Returns(false);
        mockCursorData
            .SetupSequence(x => x.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        _mockPropertiesCollection
            .Setup(x =>
                x.Aggregate(
                    It.IsAny<PipelineDefinition<PropertyModel, MongoDB.Bson.BsonDocument>>(),
                    It.IsAny<AggregateOptions>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(mockCursorCount.Object);

        _mockPropertiesCollection
            .Setup(x =>
                x.Aggregate(
                    It.IsAny<PipelineDefinition<PropertyModel, PropertyModel>>(),
                    It.IsAny<AggregateOptions>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(mockCursorData.Object);

        _service = new PropertyMongoService(
            _mockPropertiesCollection.Object,
            _mockOwnersCollection.Object,
            _mockImageSaveUseCase.Object,
            _mockImageGetUseCase.Object,
            _mockLogger.Object
        );

        // Act
        var result = await _service.GetAll(filter);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.TotalCount.Should().Be(1);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Test]
    public void Constructor_ShouldInitializeCollections_WhenCalledWithSettings()
    {
        // Arrange
        var mockOptions = new Mock<IOptions<StoreDatabaseSettings>>();
        var settings = new StoreDatabaseSettings
        {
            ConnectionString = "mongodb://localhost:27017",
            DatabaseName = "TestDatabase",
            PropertyCollectionName = "TestProperties",
            OwnerCollectionName = "TestOwners",
        };
        mockOptions.Setup(x => x.Value).Returns(settings);

        var mockBuketGateway = new Mock<BuketGateway>();
        var mockBuketSaveUseCase = new Mock<BuketSaveUseCase>(mockBuketGateway.Object);
        var mockImageGateway = new Mock<ImageGateway>();
        var mockImageSaveUseCase = new Mock<ImageSaveUseCase>(mockImageGateway.Object);
        var mockImageGetUseCase = new Mock<ImageGetUseCase>(mockImageGateway.Object);
        var mockLogger = new Mock<ILogger<PropertyMongoService>>();

        // Act
        var service = new PropertyMongoService(
            mockLogger.Object,
            mockImageSaveUseCase.Object,
            mockImageGetUseCase.Object,
            mockOptions.Object
        );

        // Assert
        service.Should().NotBeNull();
    }
}
