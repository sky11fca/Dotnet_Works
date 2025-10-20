using LAB2.Persistence;

namespace LAB2.Features.Books;

public class DeleteBookCommand(BookContext context, ILogger<DeleteBookCommand> logger)
{

    
    public async Task<IResult> ExecuteAsync(DeleteBookRequest request)
    {
        logger.LogInformation("Deleting book with id: {Id}", request.Id);
        
        var book = await context.Books.FindAsync(request.Id);
        if (book == null)
        {
            return Results.NotFound();
        }
        
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        
        logger.LogInformation("Book deleted");
        return Results.NoContent();
    }
}