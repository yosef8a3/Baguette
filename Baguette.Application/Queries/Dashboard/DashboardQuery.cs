using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;
using MediatR;

namespace Baguette.Application.Queries.Dashboard;

public record DashboardQuery() : IRequest;

public class DashboardQueryHandler : IRequestHandler<DashboardQuery>
{
    private readonly IInventoryRepository _repository;

    public DashboardQueryHandler(IInventoryRepository repository)
    {
      _repository = repository; 
    }

    public async Task Handle(DashboardQuery request, CancellationToken cancellationToken)
    {
       await _repository.GetAllAsync();
    }
}
