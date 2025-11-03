namespace BookManagement.Features.Books;

public record Book(
    string Title, 
    string Author, 
    string ISBN, 
    BookCategory Category, 
    decimal Price, 
    DateTime PublishedDate, 
    string? CoverImageUrl, 
    bool IsAvailable, 
    int StockQuantity = 0
    );