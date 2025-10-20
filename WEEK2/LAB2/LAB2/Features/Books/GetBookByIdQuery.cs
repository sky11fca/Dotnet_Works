using LAB2.Persistence;

namespace LAB2.Features.Books;

public class GetBookByIdQuery(BookContext context, ILogger<GetBookByIdQuery> logger)
{

    
    public async Task<IResult> ExecuteAsync(Guid id)
    {
        logger.LogInformation("Getting book with id: {Id}", id);
        var book = await context.Books.FindAsync(id);
        logger.LogInformation("Book retrieved");
        
        return book is not null ? Results.Ok(book) : Results.NotFound();
    }
}