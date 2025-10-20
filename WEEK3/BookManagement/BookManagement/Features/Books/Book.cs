namespace BookManagement.Features.Books;

public record Book(string Title, string Author, string ISBN, BookCategory Category, int price, DateTime PublishedDate, string? CoverImageUrl, bool IsAvailable, int StockQuantity);