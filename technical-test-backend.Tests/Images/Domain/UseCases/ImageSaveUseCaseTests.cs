using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Module.Images;
using Moq;

namespace technical_test_backend.Tests.Images.Domain.UseCases;

[TestFixture]
public class ImageSaveUseCaseTests
{
    private Mock<ImageGateway> _imageGatewayMock = null!;
    private ImageSaveUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _imageGatewayMock = new Mock<ImageGateway>();
        _useCase = new ImageSaveUseCase(_imageGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidImage_ShouldReturnSavedImage()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        var fileName = "test.jpg";
        var content = "fake image content";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.Length).Returns(ms.Length);
        fileMock.Setup(f => f.OpenReadStream()).Returns(ms);
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");

        var expectedImage = new Image("507f1f77bcf86cd799439011", "/images/test.jpg", true);

        _imageGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ReturnsAsync(expectedImage);

        // Act
        var result = await _useCase.Invoke(fileMock.Object);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(expectedImage.IdImage);
        result.File.Should().Be(expectedImage.File);
        result.Enabled.Should().BeTrue();

        _imageGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentImageTypes_ShouldReturnSavedImage()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("photo.png");
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.ContentType).Returns("image/png");

        var expectedImage = new Image("507f1f77bcf86cd799439012", "/images/photo.png", true);

        _imageGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ReturnsAsync(expectedImage);

        // Act
        var result = await _useCase.Invoke(fileMock.Object);

        // Assert
        result.Should().NotBeNull();
        result.File.Should().Contain(".png");
        _imageGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenGatewayThrowsException_ShouldPropagateException()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.jpg");

        _imageGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(fileMock.Object);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Database error");

        _imageGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }

    [Test]
    public async Task Invoke_WithLargeImage_ShouldReturnSavedImage()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("large-image.jpg");
        fileMock.Setup(f => f.Length).Returns(5 * 1024 * 1024); // 5MB
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");

        var expectedImage = new Image("507f1f77bcf86cd799439013", "/images/large-image.jpg", true);

        _imageGatewayMock.Setup(x => x.Save(fileMock.Object))
            .ReturnsAsync(expectedImage);

        // Act
        var result = await _useCase.Invoke(fileMock.Object);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(expectedImage.IdImage);
        _imageGatewayMock.Verify(x => x.Save(fileMock.Object), Times.Once);
    }
}
