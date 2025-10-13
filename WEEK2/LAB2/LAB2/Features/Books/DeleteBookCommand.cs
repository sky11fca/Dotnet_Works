using LAB2.Persistence;

namespace LAB2.Features.Books;

public class DeleteBookCommand(BookContext context)
{
    private readonly BookContext _context = context;
    
    public async Task<IResult> ExecuteAsync(DeleteBookRequest request)
    {
        var book = await _context.Books.FindAsync(request.Id);
        if (book == null)
        {
            return Results.NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return Results.NoContent();
    }
}