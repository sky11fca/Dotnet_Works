using LAB2.Persistence;

namespace LAB2.Features.Books;

public class GetBookByIdQuery(BookContext context)
{
    private readonly BookContext _context = context;
    
    public async Task<IResult> ExecuteAsync(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        return book is not null ? Results.Ok(book) : Results.NotFound();
    }
}