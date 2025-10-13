using UserManagement.Persistence.Users;

namespace UserManagement.Features.Users;

public class DeleteUserHandler(UserManagementContext context)
{
    public async Task Handle(DeleteUserRequest request)
    {
        var user = await context.Users.FindAsync(request.Id);
        if (user != null)
        {
            context.Users.Remove(user);
            await context.SaveChangesAsync();
        }
    }
}