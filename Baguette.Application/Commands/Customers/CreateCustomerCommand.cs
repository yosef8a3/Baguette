using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.ValueObjects;

namespace Baguette.Application.Commands.Customers;

public record CreateCustomerCommand(string Name, string PhoneNumber, DateTime DueDate, decimal Limit)
    : IRequest<CustomerDto>;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _repository;

    public CreateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer(
            request.Name,
            request.PhoneNumber,
            new PaymentTerms(request.DueDate),
            new CustomerCredit(request.Limit, 0)
        );

        await _repository.InsertOneAsync(customer);

        return new CustomerDto(customer.Name, customer.PhoneNumber,
            customer.PaymentTerms.DueDate, customer.Credit.Limit, customer.Credit.Used);
    }
}
