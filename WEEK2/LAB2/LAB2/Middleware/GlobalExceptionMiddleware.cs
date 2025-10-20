using System.Net;
using System.Text.Json;
using LAB2.Exceptions;

namespace LAB2.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<GlobalExceptionMiddleware> logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;   
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        ErrorResponse errorResponse;

        int statusCode;

        switch (exception)
        {
          case ValidationException validationEx:
              errorResponse = new ErrorResponse(validationEx.ErrorCode, validationEx.Message, validationEx.Errors)
              {
                  TraceId = context.TraceIdentifier
              };
              statusCode = validationEx.StatusCode;
              break;
          case BaseException baseEx:
              errorResponse = new ErrorResponse(baseEx.ErrorCode, baseEx.Message)
              {
                  TraceId = context.TraceIdentifier
              };
              statusCode = baseEx.StatusCode;
              break;
          
          default:
              errorResponse = new ErrorResponse("INTERNAL_SERVER_ERROR", "Unexpected error occured")
              {
                  TraceId = context.TraceIdentifier
              };
              statusCode = (int)HttpStatusCode.InternalServerError;
              break;
        }
        
        context.Response.StatusCode = statusCode;
        var response = JsonSerializer.Serialize(errorResponse);
        await context.Response.WriteAsync(response);
    }
}