using UserManagement.Features;
using UserManagement.Persistence.Users;
using UserManagement.Validators;

namespace UserManagement.Features.Users;

public class CreateUserHandler(UserManagementContext context)
{
    private readonly UserManagementContext _context = context;

    public async Task<IResult> Handle(CreateUserRequest request)
    {
        var validator = new CreateUserValidator();
        var validatorResult = await validator.ValidateAsync(request);
        if (!validatorResult.IsValid)
        {
            return Results.BadRequest(validatorResult.Errors);
        }
        
        var user = new User(Guid.NewGuid(), request.Name, request.Email);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        return Results.Created($"/users/{user.Id}", user);
    }
}