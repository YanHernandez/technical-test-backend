using FluentAssertions;
using Microsoft.Extensions.Logging;
using Module.Properties;
using Module.Seeds;
using Moq;

namespace technical_test_backend.Tests.Seeds.Infrastructure.Services;

[TestFixture]
public class SeedServiceTests
{
    private Mock<PropertySaveUseCase> _propertySaveUseCaseMock = null!;
    private Mock<ILogger<SeedService>> _loggerMock = null!;
    private SeedService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var mockPropertyGateway = new Mock<PropertyGateway>();
        _propertySaveUseCaseMock = new Mock<PropertySaveUseCase>(mockPropertyGateway.Object);
        _loggerMock = new Mock<ILogger<SeedService>>();
        _service = new SeedService(_propertySaveUseCaseMock.Object, _loggerMock.Object);
    }

    [Test]
    public void Constructor_ShouldInitializeService()
    {
        // Arrange & Act
        var service = new SeedService(_propertySaveUseCaseMock.Object, _loggerMock.Object);

        // Assert
        service.Should().NotBeNull();
    }

    [Test]
    public void GetContentType_WithJpgExtension_ShouldReturnImageJpeg()
    {
        // Arrange
        var fileName = "test.jpg";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/jpeg");
    }

    [Test]
    public void GetContentType_WithJpegExtension_ShouldReturnImageJpeg()
    {
        // Arrange
        var fileName = "test.jpeg";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/jpeg");
    }

    [Test]
    public void GetContentType_WithPngExtension_ShouldReturnImagePng()
    {
        // Arrange
        var fileName = "test.png";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/png");
    }

    [Test]
    public void GetContentType_WithGifExtension_ShouldReturnImageGif()
    {
        // Arrange
        var fileName = "test.gif";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/gif");
    }

    [Test]
    public void GetContentType_WithWebpExtension_ShouldReturnImageWebp()
    {
        // Arrange
        var fileName = "test.webp";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/webp");
    }

    [Test]
    public void GetContentType_WithBmpExtension_ShouldReturnImageBmp()
    {
        // Arrange
        var fileName = "test.bmp";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/bmp");
    }

    [Test]
    public void GetContentType_WithUnknownExtension_ShouldReturnOctetStream()
    {
        // Arrange
        var fileName = "test.xyz";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("application/octet-stream");
    }

    [Test]
    public void GetContentType_WithUppercaseExtension_ShouldReturnCorrectType()
    {
        // Arrange
        var fileName = "test.PNG";
        var getContentTypeMethod = typeof(SeedService).GetMethod(
            "GetContentType",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
        );

        // Act
        var result = getContentTypeMethod?.Invoke(_service, new object[] { fileName }) as string;

        // Assert
        result.Should().Be("image/png");
    }
}
