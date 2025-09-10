using Xunit;
using FluentAssertions;
using Moq;
using Baguette.Application.Queries.Customers;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.ValueObjects;

namespace Baguette.Tests.Queries.Customers;

public class GetCustomerByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnCustomer_WhenExists()
    {
        // Arrange
        var repoMock = new Mock<ICustomerRepository>();
        var customer = new Customer(
            "Reza",
            "09121234567",
            new PaymentTerms(DateTime.UtcNow.AddDays(10)),
            new CustomerCredit(2000, 0)
        );

        repoMock.Setup(r => r.GetByIdAsync(customer.Id)).ReturnsAsync(customer);

        var handler = new GetCustomerByIdQueryHandler(repoMock.Object);
        var query = new GetCustomerByIdQuery(customer.Id);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Reza");
        result.Limit.Should().Be(2000);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenCustomerDoesNotExist()
    {
        // Arrange
        var repoMock = new Mock<ICustomerRepository>();
        repoMock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Customer?)null);

        var handler = new GetCustomerByIdQueryHandler(repoMock.Object);
        var query = new GetCustomerByIdQuery("non-existent-id");

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
