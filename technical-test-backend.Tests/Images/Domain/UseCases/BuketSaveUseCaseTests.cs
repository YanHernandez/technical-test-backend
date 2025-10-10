using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Module.Images;
using Moq;

namespace technical_test_backend.Tests.Images.Domain.UseCases;

[TestFixture]
public class BuketSaveUseCaseTests
{
    private Mock<BuketGateway> _buketGatewayMock = null!;
    private BuketSaveUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _buketGatewayMock = new Mock<BuketGateway>();
        _useCase = new BuketSaveUseCase(_buketGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidFile_ShouldReturnFilePath()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        var fileName = "test.jpg";
        var content = "fake file content";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.Length).Returns(ms.Length);
        fileMock.Setup(f => f.OpenReadStream()).Returns(ms);
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");

        var expectedPath = "/images/test.jpg";

        _buketGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ReturnsAsync(expectedPath);

        // Act
        var result = await _useCase.Invoke(fileMock.Object);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be(expectedPath);

        _buketGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WithPngFile_ShouldReturnFilePath()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("photo.png");
        fileMock.Setup(f => f.Length).Returns(2048);
        fileMock.Setup(f => f.ContentType).Returns("image/png");

        var expectedPath = "/images/photo.png";

        _buketGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ReturnsAsync(expectedPath);

        // Act
        var result = await _useCase.Invoke(fileMock.Object);

        // Assert
        result.Should().NotBeNull();
        result.Should().Contain(".png");
        _buketGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenGatewayThrowsException_ShouldPropagateException()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.jpg");

        _buketGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ThrowsAsync(new Exception("Storage error"));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(fileMock.Object);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Storage error");

        _buketGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WithLargeFile_ShouldReturnFilePath()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("large-file.jpg");
        fileMock.Setup(f => f.Length).Returns(10 * 1024 * 1024); // 10MB
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");

        var expectedPath = "/images/large-file.jpg";

        _buketGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ReturnsAsync(expectedPath);

        // Act
        var result = await _useCase.Invoke(fileMock.Object);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be(expectedPath);
        _buketGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WithInvalidFile_ShouldThrowArgumentException()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("invalid.txt");
        fileMock.Setup(f => f.Length).Returns(0);

        _buketGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ThrowsAsync(new ArgumentException("Archivo no válido"));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(fileMock.Object);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Archivo no válido");

        _buketGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_MultipleSaves_ShouldCallGatewayMultipleTimes()
    {
        // Arrange
        var fileMock1 = new Mock<IFormFile>();
        fileMock1.Setup(f => f.FileName).Returns("file1.jpg");
        fileMock1.Setup(f => f.Length).Returns(1024);

        var fileMock2 = new Mock<IFormFile>();
        fileMock2.Setup(f => f.FileName).Returns("file2.jpg");
        fileMock2.Setup(f => f.Length).Returns(2048);

        _buketGatewayMock.Setup(x => x.Save(fileMock1.Object))
            .ReturnsAsync("/images/file1.jpg");
        _buketGatewayMock.Setup(x => x.Save(fileMock2.Object))
            .ReturnsAsync("/images/file2.jpg");

        // Act
        var result1 = await _useCase.Invoke(fileMock1.Object);
        var result2 = await _useCase.Invoke(fileMock2.Object);

        // Assert
        result1.Should().Be("/images/file1.jpg");
        result2.Should().Be("/images/file2.jpg");

        _buketGatewayMock.Verify(x => x.Save(fileMock1.Object), Times.Once);
        _buketGatewayMock.Verify(x => x.Save(fileMock2.Object), Times.Once);
    }
}
