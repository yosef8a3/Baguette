using Baguette.Domain.Enums;

namespace Baguette.Domain.Entities;

public class Product
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public ProductCategory Category { get; private set; }
    public string RecipeId { get; private set; }

    public Product(string name, decimal price, ProductCategory category, string recipeId)
    {
        Name = name;
        Price = price;
        Category = category;
        RecipeId = recipeId;
    }
}
