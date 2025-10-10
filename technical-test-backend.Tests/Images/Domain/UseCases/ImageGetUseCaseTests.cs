using FluentAssertions;
using Module.Images;
using Moq;

namespace technical_test_backend.Tests.Images.Domain.UseCases;

[TestFixture]
public class ImageGetUseCaseTests
{
    private Mock<ImageGateway> _imageGatewayMock = null!;
    private ImageGetUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _imageGatewayMock = new Mock<ImageGateway>();
        _useCase = new ImageGetUseCase(_imageGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidImageId_ShouldReturnImage()
    {
        // Arrange
        var imageId = "507f1f77bcf86cd799439011";
        var expectedImage = new Image(imageId, "/images/test.jpg", true);

        _imageGatewayMock.Setup(x => x.Get(imageId))
            .ReturnsAsync(expectedImage);

        // Act
        var result = await _useCase.Invoke(imageId);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(imageId);
        result.File.Should().Be("/images/test.jpg");
        result.Enabled.Should().BeTrue();

        _imageGatewayMock.Verify(x => x.Get(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentImageId_ShouldReturnCorrectImage()
    {
        // Arrange
        var imageId = "507f1f77bcf86cd799439012";
        var expectedImage = new Image(imageId, "/images/photo.png", false);

        _imageGatewayMock.Setup(x => x.Get(imageId))
            .ReturnsAsync(expectedImage);

        // Act
        var result = await _useCase.Invoke(imageId);

        // Assert
        result.Should().NotBeNull();
        result.IdImage.Should().Be(imageId);
        result.File.Should().Be("/images/photo.png");
        result.Enabled.Should().BeFalse();

        _imageGatewayMock.Verify(x => x.Get(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenImageNotFound_ShouldReturnNull()
    {
        // Arrange
        var imageId = "nonexistent123";

        _imageGatewayMock.Setup(x => x.Get(imageId))
            .ReturnsAsync((Image)null!);

        // Act
        var result = await _useCase.Invoke(imageId);

        // Assert
        result.Should().BeNull();
        _imageGatewayMock.Verify(x => x.Get(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenGatewayThrowsException_ShouldPropagateException()
    {
        // Arrange
        var imageId = "507f1f77bcf86cd799439011";

        _imageGatewayMock.Setup(x => x.Get(imageId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(imageId);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Database error");

        _imageGatewayMock.Verify(x => x.Get(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithEmptyImageId_ShouldCallGateway()
    {
        // Arrange
        var imageId = string.Empty;
        var expectedImage = new Image(imageId, "/images/default.jpg", true);

        _imageGatewayMock.Setup(x => x.Get(imageId))
            .ReturnsAsync(expectedImage);

        // Act
        var result = await _useCase.Invoke(imageId);

        // Assert
        result.Should().NotBeNull();
        _imageGatewayMock.Verify(x => x.Get(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_MultipleGets_ShouldCallGatewayMultipleTimes()
    {
        // Arrange
        var imageId1 = "507f1f77bcf86cd799439011";
        var imageId2 = "507f1f77bcf86cd799439012";
        var image1 = new Image(imageId1, "/images/test1.jpg", true);
        var image2 = new Image(imageId2, "/images/test2.jpg", true);

        _imageGatewayMock.Setup(x => x.Get(imageId1)).ReturnsAsync(image1);
        _imageGatewayMock.Setup(x => x.Get(imageId2)).ReturnsAsync(image2);

        // Act
        var result1 = await _useCase.Invoke(imageId1);
        var result2 = await _useCase.Invoke(imageId2);

        // Assert
        result1.Should().NotBeNull();
        result1.IdImage.Should().Be(imageId1);
        result2.Should().NotBeNull();
        result2.IdImage.Should().Be(imageId2);

        _imageGatewayMock.Verify(x => x.Get(imageId1), Times.Once);
        _imageGatewayMock.Verify(x => x.Get(imageId2), Times.Once);
    }
}
