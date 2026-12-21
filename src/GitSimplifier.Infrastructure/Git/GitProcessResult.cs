namespace GitSimplifier.Infrastructure.Git;

internal sealed record GitProcessResult(int ExitCode, string StandardOutput, string StandardError)
{
    public bool IsSuccess => ExitCode == 0;
}
