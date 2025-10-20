namespace LAB2.Middleware;

public class ErrorResponse()
{
    public string ErrorCode { get; set; }
    public string Message { get; set; }
    
    public string TraceId { get; set; }
    public List<string> Details { get; set; }
    public ErrorResponse(string errorCode, string message) : this()
    {
        ErrorCode = errorCode;
        Message = message;
    }

    public ErrorResponse(string errorCode, string message, List<string> details) : this(errorCode, message)
    {
        Details = details;   
    }
}