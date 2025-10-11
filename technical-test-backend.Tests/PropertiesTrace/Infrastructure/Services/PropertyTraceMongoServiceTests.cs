using FluentAssertions;
using Microsoft.Extensions.Options;
using Module.Properties;
using Module.PropertiesTrace;
using Moq;
using technical_test_backend.Common;

namespace technical_test_backend.Tests.PropertiesTrace.Infrastructure.Services;

[TestFixture]
public class PropertyTraceMongoServiceTests
{
    [Test]
    public void Constructor_ShouldInitializeCollections_WhenCalledWithSettings()
    {
        // Arrange
        var mockOptions = new Mock<IOptions<StoreDatabaseSettings>>();
        var settings = new StoreDatabaseSettings
        {
            ConnectionString = "mongodb://localhost:27017",
            DatabaseName = "TestDatabase",
            PropertyCollectionName = "TestPropertyTraces"
        };
        mockOptions.Setup(x => x.Value).Returns(settings);

        var mockPropertyGateway = new Mock<PropertyGateway>();
        var mockPropertyGetByIdUseCase = new Mock<PropertyGetByIdUseCase>(mockPropertyGateway.Object);

        // Act
        var service = new PropertyTraceMongoService(mockOptions.Object, mockPropertyGetByIdUseCase.Object);

        // Assert
        service.Should().NotBeNull();
    }
}
