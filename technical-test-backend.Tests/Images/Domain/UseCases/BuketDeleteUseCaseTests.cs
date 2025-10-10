using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Module.Images;
using Moq;

namespace technical_test_backend.Tests.Images.Domain.UseCases;

[TestFixture]
public class BuketDeleteUseCaseTests
{
    private Mock<BuketGateway> _mockBuketGateway = null!;
    private BuketDeleteUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        _mockBuketGateway = new Mock<BuketGateway>();
        _useCase = new BuketDeleteUseCase(_mockBuketGateway.Object);
    }

    [Test]
    public async Task Invoke_ShouldCallGatewayDelete_WithCorrectPath()
    {
        // Arrange
        var path = "/images/test-image.jpg";
        
        _mockBuketGateway.Setup(x => x.Delete(path))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(path);

        // Assert
        _mockBuketGateway.Verify(x => x.Delete(path), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentPath_ShouldCallGatewayDelete()
    {
        // Arrange
        var path = "/bucket/folder/image.png";
        
        _mockBuketGateway.Setup(x => x.Delete(path))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(path);

        // Assert
        _mockBuketGateway.Verify(x => x.Delete(path), Times.Once);
    }

    [Test]
    public async Task Invoke_WhenGatewayThrowsException_ShouldPropagateException()
    {
        // Arrange
        var path = "/images/test.jpg";
        var expectedMessage = "Failed to delete from storage";

        _mockBuketGateway.Setup(x => x.Delete(path))
            .ThrowsAsync(new Exception(expectedMessage));

        // Act
        Func<Task> act = async () => await _useCase.Invoke(path);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage(expectedMessage);

        _mockBuketGateway.Verify(x => x.Delete(path), Times.Once);
    }
}
