using MediatR;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.ValueObjects;

namespace Baguette.Application.Commands.Recipes;

public record CreateRecipeCommand(string ProductId, List<RecipeIngredient> Ingredients) : IRequest<string>;

public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, string>
{
    private readonly IRecipeRepository _repository;

    public CreateRecipeCommandHandler(IRecipeRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = new Recipe(request.ProductId, request.Ingredients);
        await _repository.CreateAsync(recipe);
        return recipe.Id;
    }
}
