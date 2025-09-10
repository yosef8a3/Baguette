using FluentValidation;
using Baguette.Application.Commands.Customers;

namespace Baguette.Application.Validators;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3);
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\d{11}$");
        RuleFor(x => x.Limit).GreaterThan(0);
    }
}
