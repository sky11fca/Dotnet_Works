using LAB2.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LAB2.Features.Books;

public class GetAllBooksQuery(BookContext context) 
{
    private readonly BookContext _context = context;
    
    public async Task<IResult> ExecuteAsync()
    {
        var books = await _context.Books.ToListAsync();
        return Results.Ok(books);
    }
}