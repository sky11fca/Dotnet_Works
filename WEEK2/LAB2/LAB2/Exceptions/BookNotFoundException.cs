namespace LAB2.Exceptions;

public class BookNotFoundException : BaseException
{
    protected BookNotFoundException(Guid bookId) : base($"Book with ID: {bookId}, not found", 404, "BOOK_NOT_FOUND")
    {
    }
}