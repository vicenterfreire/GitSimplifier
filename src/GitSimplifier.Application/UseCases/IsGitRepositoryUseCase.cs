using GitSimplifier.Application.Abstractions;

namespace GitSimplifier.Application.UseCases;

public sealed class IsGitRepositoryUseCase
{
    private readonly IGitRepository _repository;

    public IsGitRepositoryUseCase(IGitRepository repository)
    {
        _repository = repository;
    }

    public Task<bool> ExecuteAsync(
        string repositoryPath,
        CancellationToken cancellationToken = default)
        => _repository.IsGitRepositoryAsync(repositoryPath, cancellationToken);
}
