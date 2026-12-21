using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;

namespace GitSimplifier.Application.UseCases;

public sealed class PushUseCase(IGitRepository gitRepository)
{
    public Task<GitResult> ExecuteAsync(
        string repositoryPath,
        string currentBranch,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        InputGuard.Text(currentBranch, nameof(currentBranch), "Não há branch atual para fazer push.");

        return gitRepository.PushAsync(repositoryPath, currentBranch.Trim(), cancellationToken);
    }
}
