namespace UserManagement.Features.Exceptions;

public class ValidationException : BaseException
{
    public List<string> Errors { get;}
    protected ValidationException(IEnumerable<string> errors) : 
        base("Validation Failed", 400, "VALIDATION_ERROR")
    {
        Errors = errors.ToList();
    }

    protected ValidationException(string error):
        base("Validation Failed", 400, "VALIDATION_ERROR")
    {
        Errors = new List<string>
        {
            error
        };
    }
}