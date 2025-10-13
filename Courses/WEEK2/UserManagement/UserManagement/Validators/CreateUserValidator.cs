using FluentValidation;
using UserManagement.Persistence.Users;

namespace UserManagement.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().MinimumLength(3).WithMessage("Name must be at least 3 characters long.");
        RuleFor(x => x.Email).NotNull().NotEmpty().EmailAddress().WithMessage("A valid email address is required.");
    }
    
}