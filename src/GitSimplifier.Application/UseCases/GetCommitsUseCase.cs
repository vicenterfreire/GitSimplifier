using GitSimplifier.Application.Abstractions;
using GitSimplifier.Domain.Entities;

namespace GitSimplifier.Application.UseCases;

public sealed class GetCommitsUseCase(IGitRepository gitRepository)
{
    public Task<IReadOnlyList<Commit>> ExecuteAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        return gitRepository.GetCommitsAsync(repositoryPath, cancellationToken);
    }
}
