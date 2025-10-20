namespace LAB2.Exceptions;

public class ValidationException : BaseException
{
    public List<string> Errors { get; }

    protected ValidationException(IEnumerable<string> errors) :
        base("Validation failed", 400, "Validation Error")
    {
        Errors = errors.ToList();   
    }

    protected ValidationException(string error) :
        base(error, 400, "Validation Error")
    {
        Errors = [error];
    }
}