using GitSimplifier.Application.Models;
using GitSimplifier.Domain.Entities;

namespace GitSimplifier.Application.Abstractions;

public interface IGitRepository
{
    Task<bool> IsGitRepositoryAsync(string repositoryPath, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Branch>> GetBranchesAsync(string repositoryPath, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Commit>> GetCommitsAsync(string repositoryPath, CancellationToken cancellationToken = default);

    Task<GitResult> CommitAsync(string repositoryPath, string message, CancellationToken cancellationToken = default);

    Task<GitResult> MergeAsync(string repositoryPath, string sourceBranch, CancellationToken cancellationToken = default);

    Task<GitResult> CheckoutAsync(string repositoryPath, string branchName, CancellationToken cancellationToken = default);

    Task<GitResult> PullAsync(string repositoryPath, CancellationToken cancellationToken = default);

    Task<GitResult> PushAsync(string repositoryPath, string currentBranch, CancellationToken cancellationToken = default);

    Task<GitResult> GetDiffAsync(string repositoryPath, CancellationToken cancellationToken = default);

    Task<GitResult> CreateBranchAsync(string repositoryPath, string branchName, CancellationToken cancellationToken = default);

    Task<GitResult> FetchAsync(string repositoryPath, CancellationToken cancellationToken = default);
}
