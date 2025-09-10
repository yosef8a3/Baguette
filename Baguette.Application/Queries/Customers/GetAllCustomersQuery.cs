using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Customers;

public record GetAllCustomersQuery() : IRequest<List<CustomerDto>>;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, List<CustomerDto>>
{
    private readonly ICustomerRepository _repository;

    public GetAllCustomersQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _repository.GetAllAsync();

        return customers.Select(c => new CustomerDto(            
            c.Name,
            c.PhoneNumber,
            c.PaymentTerms.DueDate,
            c.Credit.Limit,   
            c.Credit.Used 
        )).ToList();
    }
}