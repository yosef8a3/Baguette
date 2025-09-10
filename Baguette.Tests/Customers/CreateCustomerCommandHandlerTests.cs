using Xunit;
using FluentAssertions;
using Moq;
using Baguette.Application.Commands.Customers;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.ValueObjects;

namespace Baguette.Tests.Customers;

public class CreateCustomerCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateCustomer()
    {
        // Arrange
        var repoMock = new Mock<ICustomerRepository>();
        var handler = new CreateCustomerCommandHandler(repoMock.Object);

        var command = new CreateCustomerCommand("Ali", "09120000000", DateTime.UtcNow.AddDays(7), 1000);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Name.Should().Be("Ali");
        result.Limit.Should().Be(1000);
        repoMock.Verify(r => r.CreateAsync(It.IsAny<Customer>()), Times.Once);
    }
}
