using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;

namespace GitSimplifier.Application.UseCases;

public sealed class CheckoutUseCase(IGitRepository gitRepository)
{
    public Task<GitResult> ExecuteAsync(
        string repositoryPath,
        string branchName,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        InputGuard.Text(branchName, nameof(branchName), "Selecione a branch de destino.");

        return gitRepository.CheckoutAsync(repositoryPath, branchName.Trim(), cancellationToken);
    }
}
