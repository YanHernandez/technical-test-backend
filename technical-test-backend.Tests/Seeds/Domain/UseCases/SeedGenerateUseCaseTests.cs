using FluentAssertions;
using Module.Seeds;
using Moq;

namespace technical_test_backend.Tests.Seeds.Domain.UseCases;

[TestFixture]
public class SeedGenerateUseCaseTests
{
    private Mock<SeedGateway> _seedGatewayMock = null!;
    private SeedGenerateUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        _seedGatewayMock = new Mock<SeedGateway>();
        _useCase = new SeedGenerateUseCase(_seedGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidCount_ShouldGenerateProperties()
    {
        // Arrange
        var request = new SeedRequest { Count = 50 };
        var expectedResponse = new SeedResponse
        {
            PropertiesCreated = 50,
            Message = "Successfully created 50 properties"
        };

        _seedGatewayMock
            .Setup(x => x.GenerateProperties(50))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(request);

        // Assert
        result.Should().NotBeNull();
        result.PropertiesCreated.Should().Be(50);
        result.Message.Should().Be("Successfully created 50 properties");
        _seedGatewayMock.Verify(x => x.GenerateProperties(50), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDefaultCount_ShouldGenerateProperties()
    {
        // Arrange
        var request = new SeedRequest();
        var expectedResponse = new SeedResponse
        {
            PropertiesCreated = 30,
            Message = "Successfully created 30 properties"
        };

        _seedGatewayMock
            .Setup(x => x.GenerateProperties(30))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(request);

        // Assert
        result.Should().NotBeNull();
        result.PropertiesCreated.Should().Be(30);
        _seedGatewayMock.Verify(x => x.GenerateProperties(30), Times.Once);
    }

    [Test]
    public void Invoke_WithZeroCount_ShouldThrowArgumentException()
    {
        // Arrange
        var request = new SeedRequest { Count = 0 };

        // Act
        Func<Task> act = async () => await _useCase.Invoke(request);

        // Assert
        act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Count must be greater than 0*");
    }

    [Test]
    public void Invoke_WithNegativeCount_ShouldThrowArgumentException()
    {
        // Arrange
        var request = new SeedRequest { Count = -10 };

        // Act
        Func<Task> act = async () => await _useCase.Invoke(request);

        // Assert
        act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Count must be greater than 0*");
    }

    [Test]
    public void Invoke_WithCountExceeding1000_ShouldThrowArgumentException()
    {
        // Arrange
        var request = new SeedRequest { Count = 1001 };

        // Act
        Func<Task> act = async () => await _useCase.Invoke(request);

        // Assert
        act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Count cannot exceed 1000 properties*");
    }

    [Test]
    public async Task Invoke_WithMaximumAllowedCount_ShouldGenerateProperties()
    {
        // Arrange
        var request = new SeedRequest { Count = 1000 };
        var expectedResponse = new SeedResponse
        {
            PropertiesCreated = 1000,
            Message = "Successfully created 1000 properties"
        };

        _seedGatewayMock
            .Setup(x => x.GenerateProperties(1000))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _useCase.Invoke(request);

        // Assert
        result.Should().NotBeNull();
        result.PropertiesCreated.Should().Be(1000);
        _seedGatewayMock.Verify(x => x.GenerateProperties(1000), Times.Once);
    }
}
