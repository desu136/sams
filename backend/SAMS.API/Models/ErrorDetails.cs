namespace SAMS.API.Models;

public sealed class ErrorDetails
{
    public int StatusCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public IReadOnlyCollection<string> Errors { get; init; } = Array.Empty<string>();
}

