namespace UserManagement.Features.Exceptions;

public class UserNotFoundException : BaseException
{
    protected UserNotFoundException(Guid userId) : base($"User with id {userId} not found", 404, "USER_NOT_FOUND")
    {
    }
}