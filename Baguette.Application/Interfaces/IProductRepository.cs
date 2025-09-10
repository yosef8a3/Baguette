using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IProductRepository
{
    Task CreateAsync(Product product);
    Task<Product?> GetByIdAsync(string id);
    Task<List<Product>> GetAllAsync();
}
