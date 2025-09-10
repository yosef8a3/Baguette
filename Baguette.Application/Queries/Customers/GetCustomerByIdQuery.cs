using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Customers;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _repository;

    public GetCustomerByIdQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _repository.FindByIdAsync(request.Id);
        if (customer is null) return null;

        return new CustomerDto(customer.Name, customer.PhoneNumber,
            customer.PaymentTerms.DueDate, customer.Credit.Limit, customer.Credit.Used);
    }
}
