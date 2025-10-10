using FluentAssertions;
using Module.Properties;
using Moq;

namespace technical_test_backend.Tests.Properties.Domain.UseCases;

[TestFixture]
public class PropertyUpdateUseCaseTests
{
    private Mock<PropertyGateway> _propertyGatewayMock = null!;
    private PropertyUpdateUseCase _useCase = null!;

    [SetUp]
    public void SetUp()
    {
        // Arrange
        _propertyGatewayMock = new Mock<PropertyGateway>();
        _useCase = new PropertyUpdateUseCase(_propertyGatewayMock.Object);
    }

    [Test]
    public async Task Invoke_WithValidUpdate_ShouldCallGatewayUpdate()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updateProperty = new UpdateProperty
        {
            Name = "Updated Property",
            Address = "456 Updated St",
            Price = 150000,
            CodeInternal = "PROP002",
            Year = 2024,
            Owner = new CreateOwner
            {
                Name = "Updated Owner",
                Address = "789 Owner Ave",
                Birthday = new DateTime(1985, 5, 15)
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(propertyId, updateProperty))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(propertyId, updateProperty), Times.Once);
    }

    [Test]
    public async Task Invoke_WithDifferentId_ShouldCallGatewayWithCorrectId()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439012";
        var updateProperty = new UpdateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(propertyId, updateProperty))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(propertyId, updateProperty), Times.Once);
    }

    [Test]
    public async Task Invoke_WithUpdatedPrice_ShouldPassCorrectData()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updateProperty = new UpdateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 999999,
            CodeInternal = "CODE",
            Year = 2023,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(
            It.IsAny<string>(),
            It.Is<UpdateProperty>(p => p.Price == 999999)))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(
            propertyId,
            It.Is<UpdateProperty>(p => p.Price == 999999)), Times.Once);
    }

    [Test]
    public async Task Invoke_WithUpdatedYear_ShouldPassCorrectData()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updateProperty = new UpdateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2025,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(
            It.IsAny<string>(),
            It.Is<UpdateProperty>(p => p.Year == 2025)))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(
            propertyId,
            It.Is<UpdateProperty>(p => p.Year == 2025)), Times.Once);
    }

    [Test]
    public async Task Invoke_WithUpdatedOwner_ShouldPassCorrectData()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var newOwnerBirthday = new DateTime(1990, 12, 25);
        var updateProperty = new UpdateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            Owner = new CreateOwner
            {
                Name = "New Owner Name",
                Address = "New Owner Address",
                Birthday = newOwnerBirthday
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(
            It.IsAny<string>(),
            It.Is<UpdateProperty>(p => 
                p.Owner.Name == "New Owner Name" && 
                p.Owner.Birthday == newOwnerBirthday)))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(
            propertyId,
            It.Is<UpdateProperty>(p => p.Owner.Name == "New Owner Name")), Times.Once);
    }

    [Test]
    public async Task Invoke_WithAllFieldsUpdated_ShouldPassCompleteData()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updateProperty = new UpdateProperty
        {
            Name = "Completely New Name",
            Address = "Completely New Address",
            Price = 888888,
            CodeInternal = "NEWCODE",
            Year = 2026,
            Owner = new CreateOwner
            {
                Name = "Completely New Owner",
                Address = "New Owner Address",
                Birthday = new DateTime(1995, 3, 20)
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(propertyId, updateProperty))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(
            propertyId,
            It.Is<UpdateProperty>(p =>
                p.Name == "Completely New Name" &&
                p.Address == "Completely New Address" &&
                p.Price == 888888 &&
                p.CodeInternal == "NEWCODE" &&
                p.Year == 2026 &&
                p.Owner.Name == "Completely New Owner")), Times.Once);
    }

    [Test]
    public async Task Invoke_MultipleCalls_ShouldCallGatewayMultipleTimes()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updateProperty = new UpdateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(propertyId, updateProperty))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Invoke(propertyId, updateProperty);
        await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        _propertyGatewayMock.Verify(x => x.Update(propertyId, updateProperty), Times.Exactly(2));
    }

    [Test]
    public async Task Invoke_ShouldCompleteSuccessfully()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        var updateProperty = new UpdateProperty
        {
            Name = "Property",
            Address = "Address",
            Price = 100000,
            CodeInternal = "CODE",
            Year = 2023,
            Owner = new CreateOwner
            {
                Name = "Owner",
                Address = "Owner Address",
                Birthday = DateTime.Now
            }
        };

        _propertyGatewayMock.Setup(x => x.Update(propertyId, updateProperty))
            .Returns(Task.CompletedTask);

        // Act
        Func<Task> act = async () => await _useCase.Invoke(propertyId, updateProperty);

        // Assert
        await act.Should().NotThrowAsync();
    }
}
