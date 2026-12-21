using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;

namespace GitSimplifier.Application.UseCases;

public sealed class CreateBranchUseCase(IGitRepository gitRepository)
{
    public Task<GitResult> ExecuteAsync(
        string repositoryPath,
        string branchName,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        InputGuard.Text(branchName, nameof(branchName), "Informe o nome da nova branch.");

        return gitRepository.CreateBranchAsync(repositoryPath, branchName.Trim(), cancellationToken);
    }
}
