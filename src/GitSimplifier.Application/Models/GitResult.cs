namespace GitSimplifier.Application.Models;

public sealed record GitResult(bool IsSuccess, string Message)
{
    public static GitResult Success(string message) => new(true, message.Trim());

    public static GitResult Failure(string message) => new(false, message.Trim());
}
