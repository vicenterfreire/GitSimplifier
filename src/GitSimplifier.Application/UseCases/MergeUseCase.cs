using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;

namespace GitSimplifier.Application.UseCases;

public sealed class MergeUseCase(IGitRepository gitRepository)
{
    public Task<GitResult> ExecuteAsync(
        string repositoryPath,
        string sourceBranch,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        InputGuard.Text(sourceBranch, nameof(sourceBranch), "Selecione a branch de origem do merge.");

        return gitRepository.MergeAsync(repositoryPath, sourceBranch.Trim(), cancellationToken);
    }
}
