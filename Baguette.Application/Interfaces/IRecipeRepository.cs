using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IRecipeRepository
{
    Task CreateAsync(Recipe recipe);
    Task<Recipe?> GetByProductIdAsync(string productId);
}
