using FluentValidation;
using LAB2.Features.Books;

namespace LAB2.Validators;

public class CreateBookValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Author).NotEmpty().NotNull();
        RuleFor(x => x.Title).NotEmpty().NotNull();
        RuleFor(x => x.ISBN).NotEmpty().NotNull().MinimumLength(8).WithMessage("ISBN must be 8 characters long");
    }
}