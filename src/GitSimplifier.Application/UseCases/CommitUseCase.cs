using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.Models;

namespace GitSimplifier.Application.UseCases;

public sealed class CommitUseCase(IGitRepository gitRepository)
{
    public Task<GitResult> ExecuteAsync(
        string repositoryPath,
        string message,
        CancellationToken cancellationToken = default)
    {
        InputGuard.RepositoryPath(repositoryPath);
        InputGuard.Text(message, nameof(message), "A mensagem do commit é obrigatória.");

        return gitRepository.CommitAsync(repositoryPath, message.Trim(), cancellationToken);
    }
}
