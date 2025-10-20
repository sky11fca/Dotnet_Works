using LAB2.Persistence;
using LAB2.Validators;

namespace LAB2.Features.Books;

public class CreateBookCommand(BookContext context, ILogger<CreateBookCommand> logger)
{
    
    public async Task<IResult> ExecuteAsync(CreateBookRequest request)
    {
        logger.LogInformation("Creating a new book with title: {Title}, author: {Author} and ISBN: {ISBN}", request.Title, request.Author, request.ISBN);
        //TODO: Middleware for Validator
        var validator = new CreateBookValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }
        
        var book = new Book(Guid.NewGuid(), request.Title, request.Author, request.ISBN);
        context.Books.Add(book);
        await context.SaveChangesAsync();
        logger.LogInformation("Book created");    
        
        return Results.Created($"/books/{book.Id}", book);
    }
}