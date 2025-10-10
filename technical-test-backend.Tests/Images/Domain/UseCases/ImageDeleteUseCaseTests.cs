using FluentAssertions;
using Module.Images;
using Moq;

namespace technical_test_backend.Tests.Images.Domain.UseCases;

[TestFixture]
public class ImageDeleteUseCaseTests
{
    private Mock<ImageGateway> _imageGatewayMock = null!;
    private ImageDeleteUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _imageGatewayMock = new Mock<ImageGateway>();
        _useCase = new ImageDeleteUseCase(_imageGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidImageId_ShouldDeleteImage()
    {
        // Arrange
        var imageId = "507f1f77bcf86cd799439011";

        _imageGatewayMock.Setup(x => x.Delete(imageId))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(imageId);

        // Assert
        _imageGatewayMock.Verify(x => x.Delete(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentImageId_ShouldDeleteCorrectImage()
    {
        // Arrange
        var imageId = "507f1f77bcf86cd799439012";

        _imageGatewayMock.Setup(x => x.Delete(imageId))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(imageId);

        // Assert
        _imageGatewayMock.Verify(x => x.Delete(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenGatewayThrowsException_ShouldPropagateException()
    {
        // Arrange
        var imageId = "507f1f77bcf86cd799439011";

        _imageGatewayMock.Setup(x => x.Delete(imageId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(imageId);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Database error");

        _imageGatewayMock.Verify(x => x.Delete(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WithEmptyImageId_ShouldCallGateway()
    {
        // Arrange
        var imageId = string.Empty;

        _imageGatewayMock.Setup(x => x.Delete(imageId))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(imageId);

        // Assert
        _imageGatewayMock.Verify(x => x.Delete(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenImageNotFound_ShouldPropagateException()
    {
        // Arrange
        var imageId = "nonexistent123";

        _imageGatewayMock.Setup(x => x.Delete(imageId))
            .ThrowsAsync(new KeyNotFoundException("Image not found"));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(imageId);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("Image not found");

        _imageGatewayMock.Verify(x => x.Delete(imageId), Times.Once);
    }

    [Test]
    public async Task Invoke_MultipleDeletes_ShouldCallGatewayMultipleTimes()
    {
        // Arrange
        var imageId1 = "507f1f77bcf86cd799439011";
        var imageId2 = "507f1f77bcf86cd799439012";

        _imageGatewayMock.Setup(x => x.Delete(It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(imageId1);
        await _useCase.Invoke(imageId2);

        // Assert
        _imageGatewayMock.Verify(x => x.Delete(imageId1), Times.Once);
        _imageGatewayMock.Verify(x => x.Delete(imageId2), Times.Once);
    }
}
