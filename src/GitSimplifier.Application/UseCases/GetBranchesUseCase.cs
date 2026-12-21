using GitSimplifier.Application.Abstractions;
using GitSimplifier.Domain.Entities;

namespace GitSimplifier.Application.UseCases;

public sealed class GetBranchesUseCase(IGitRepository gitRepository)
{
    public Task<IReadOnlyList<Branch>> ExecuteAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        return gitRepository.GetBranchesAsync(repositoryPath, cancellationToken);
    }
}
