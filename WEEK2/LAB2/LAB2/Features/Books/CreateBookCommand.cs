using LAB2.Persistence;
using LAB2.Validators;

namespace LAB2.Features.Books;

public class CreateBookCommand(BookContext context)
{
    private readonly BookContext _context = context;
    
    public async Task<IResult> ExecuteAsync(CreateBookRequest request)
    {
        
        var validator = new CreateBookValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }
        
        
        var book = new Book(Guid.NewGuid(), request.Title, request.Author, request.ISBN);
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        
        return Results.Created($"/books/{book.Id}", book);
    }
}