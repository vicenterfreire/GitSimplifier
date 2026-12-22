using System.Globalization;
using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;
using GitSimplifier.Domain.Entities;

namespace GitSimplifier.Infrastructure.Git;

public sealed class GitCliRepository : IGitRepository
{
    private const int CommitLimit = 200;

    private readonly GitProcessRunner _runner = new();

    public async Task<bool> IsGitRepositoryAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(
            repositoryPath,
            cancellationToken,
            "rev-parse",
            "--is-inside-work-tree");

        return result.IsSuccess
            && string.Equals(result.StandardOutput.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<IReadOnlyList<Branch>> GetBranchesAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(
            repositoryPath,
            cancellationToken,
            "--no-pager",
            "branch",
            "--no-color",
            "--format=%(refname:short)%09%(objectname:short)%09%(HEAD)");

        EnsureSuccess(result);

        return SplitLines(result.StandardOutput)
            .Select(ParseBranch)
            .ToArray();
    }

    public async Task<IReadOnlyList<Commit>> GetCommitsAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
    {
        const string format = "--pretty=format:%H%x09%h%x09%an%x09%ad%x09%s";

        var result = await RunAsync(
            repositoryPath,
            cancellationToken,
            "--no-pager",
            "log",
            "--no-color",
            "--date=iso-strict",
            format,
            $"--max-count={CommitLimit}");

        EnsureSuccess(result);

        return SplitLines(result.StandardOutput)
            .Select(ParseCommit)
            .ToArray();
    }

    public Task<GitResult> CommitAsync(
        string repositoryPath,
        string message,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "commit", "-m", message);

    public Task<GitResult> MergeAsync(
        string repositoryPath,
        string sourceBranch,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "merge", "--no-edit", sourceBranch);

    public Task<GitResult> CheckoutAsync(
        string repositoryPath,
        string branchName,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "switch", branchName);

    public Task<GitResult> PullAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "pull", "--ff-only");

    public async Task<GitResult> PushAsync(
        string repositoryPath,
        string currentBranch,
        CancellationToken cancellationToken = default)
    {
        var hasUpstream = await HasUpstreamAsync(repositoryPath, cancellationToken);

        string[] arguments = hasUpstream
            ? ["push"]
            : ["push", "-u", "origin", currentBranch];

        return await ExecuteAsync(repositoryPath, cancellationToken, arguments);
    }

    public Task<GitResult> GetDiffAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "--no-pager", "diff", "--no-color");

    public Task<GitResult> CreateBranchAsync(
        string repositoryPath,
        string branchName,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "switch", "-c", branchName);

    public Task<GitResult> FetchAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(repositoryPath, cancellationToken, "fetch", "--all", "--prune");

    private async Task<bool> HasUpstreamAsync(
        string repositoryPath,
        CancellationToken cancellationToken)
    {
        var result = await RunAsync(
            repositoryPath,
            cancellationToken,
            "rev-parse",
            "--abbrev-ref",
            "--symbolic-full-name",
            "@{u}");

        return result.IsSuccess && !string.IsNullOrWhiteSpace(result.StandardOutput);
    }

    private Task<GitProcessResult> RunAsync(
        string repositoryPath,
        CancellationToken cancellationToken,
        params string[] arguments)
        => _runner.RunAsync(repositoryPath, arguments, cancellationToken);

    private async Task<GitResult> ExecuteAsync(
        string repositoryPath,
        CancellationToken cancellationToken,
        params string[] arguments)
    {
        var result = await RunAsync(repositoryPath, cancellationToken, arguments);
        return ToGitResult(result);
    }

    private static IEnumerable<string> SplitLines(string output)
        => output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    private static Branch ParseBranch(string line)
    {
        var parts = line.Split('\t');
        if (parts.Length < 3)
        {
            throw new InvalidOperationException($"Saída inesperada do git ao listar branches: '{line}'.");
        }

        return new Branch(
            Name: parts[0],
            ShortSha: parts[1],
            IsCurrent: parts[2] == "*");
    }

    private static Commit ParseCommit(string line)
    {
        var parts = line.Split('\t', 5);
        if (parts.Length < 5)
        {
            throw new InvalidOperationException($"Saída inesperada do git ao listar commits: '{line}'.");
        }

        return new Commit(
            Sha: parts[0],
            ShortSha: parts[1],
            Author: parts[2],
            CommittedAt: DateTimeOffset.Parse(parts[3], CultureInfo.InvariantCulture, DateTimeStyles.None),
            Subject: parts[4]);
    }

    private static void EnsureSuccess(GitProcessResult result)
    {
        if (result.IsSuccess)
        {
            return;
        }

        var details = string.IsNullOrWhiteSpace(result.StandardError)
            ? result.StandardOutput
            : result.StandardError;

        throw new InvalidOperationException(
            string.IsNullOrWhiteSpace(details)
                ? "Não foi possível consultar o repositório Git."
                : details.Trim());
    }

    private static GitResult ToGitResult(GitProcessResult result)
    {
        if (result.IsSuccess)
        {
            return GitResult.Success(result.StandardOutput.Trim());
        }

        var error = string.IsNullOrWhiteSpace(result.StandardError)
            ? result.StandardOutput
            : result.StandardError;

        return GitResult.Failure(
            string.IsNullOrWhiteSpace(error)
                ? "Falha ao executar o comando Git."
                : error.Trim());
    }
}
