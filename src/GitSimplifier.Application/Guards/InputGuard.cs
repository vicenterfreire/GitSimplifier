namespace GitSimplifier.Application;

internal static class InputGuard
{
    public static void RepositoryPath(string? repositoryPath)
    {
        if (string.IsNullOrWhiteSpace(repositoryPath))
        {
            throw new ArgumentException("O caminho do repositório é obrigatório.", nameof(repositoryPath));
        }
    }

    public static void Text(string? value, string parameterName, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(message, parameterName);
        }
    }
}
