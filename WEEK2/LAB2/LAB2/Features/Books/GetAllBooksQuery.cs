using LAB2.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LAB2.Features.Books;

public class GetAllBooksQuery(BookContext context, ILogger<GetAllBooksQuery> logger) 
{


    public async Task<IResult> ExecuteAsync()
    {
        logger.LogInformation("Getting all books");
        var books = await context.Books.ToListAsync();
        logger.LogInformation("Books retrieved");
        
        return Results.Ok(books);
    }
}