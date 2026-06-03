namespace ProjetoGS.Web.Services;

/// <summary>
/// Raised by the Services layer when an HTTP call to the ApiService fails, times out,
/// or returns a non-success status that is not part of the expected contract.
/// Controllers catch this to display an error indication and never present stale data
/// (Requirements 9.6, 9.7).
/// </summary>
public class ApiServiceException : Exception
{
    public ApiServiceException(string message) : base(message)
    {
    }

    public ApiServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
