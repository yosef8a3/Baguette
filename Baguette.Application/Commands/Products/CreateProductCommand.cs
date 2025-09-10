using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.Enums;

namespace Baguette.Application.Commands.Products;

public record CreateProductCommand(string Name, decimal Price, ProductCategory Category) : IRequest<ProductDto>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _repository;

    public CreateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(request.Name, request.Price, request.Category, string.Empty);
        await _repository.CreateAsync(product);

        return new ProductDto(product.Id, product.Name, product.Price, product.Category.ToString());
    }
}
