using Microsoft.EntityFrameworkCore;
using UserManagement.Features;

namespace UserManagement.Persistence.Users;

public class UserManagementContext(DbContextOptions<UserManagementContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}