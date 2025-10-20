namespace LAB2.Exceptions;

public class BaseException : Exception 
{
    public int StatusCode { get;}
    public String ErrorCode { get;}

    protected BaseException(string message, int statusCode, string errorCode) : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
    protected BaseException(string message, Exception innerException, int statusCode, string errorCode) : 
        base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;   
    }
}