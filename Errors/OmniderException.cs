namespace Omnider.Errors;

public class OmniderException : Exception
{
    public OmniderException(string message) : base(message) { }
    public OmniderException(string message, Exception inner) : base(message, inner) { }
}

public sealed class ApiException : OmniderException
{
    public int StatusCode { get; }
    public object? Body { get; }

    public ApiException(string message, int statusCode, object? body = null)
        : base(message)
    {
        StatusCode = statusCode;
        Body = body;
    }
}
