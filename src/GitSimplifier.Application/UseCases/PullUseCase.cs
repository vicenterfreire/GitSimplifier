using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;

namespace GitSimplifier.Application.UseCases;

public sealed class PullUseCase(IGitRepository gitRepository)
{
    public Task<GitResult> ExecuteAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        return gitRepository.PullAsync(repositoryPath, cancellationToken);
    }
}
