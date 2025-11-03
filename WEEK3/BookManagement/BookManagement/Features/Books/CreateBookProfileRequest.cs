namespace BookManagement.Features.Books;

public record CreateBookProfileRequest(
    string Title,
    string Author,
    string ISBN,
    BookCategory Category,
    decimal Price,
    DateTime PublishedDate,
    string? CoverImageUrl,
    int StockQuantity = 1
    );