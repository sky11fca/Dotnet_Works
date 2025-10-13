using LAB2.Features.Books;
using Microsoft.EntityFrameworkCore;

namespace LAB2.Persistence;

public class BookContext(DbContextOptions<BookContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
}