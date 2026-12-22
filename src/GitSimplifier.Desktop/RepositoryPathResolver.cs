using System.IO;

namespace GitSimplifier.Desktop;

public static class RepositoryPathResolver
{
    private const string ArgumentName = "--repo";
    private const string InlinePrefix = ArgumentName + "=";

    public static SelectedRepository Resolve(string[] args)
    {
        var configuredPath = ReadArgument(args);
        var isExplicitPath = !string.IsNullOrWhiteSpace(configuredPath);

        var path = isExplicitPath
            ? configuredPath!
            : Environment.CurrentDirectory;

        return new SelectedRepository(Path.GetFullPath(path), isExplicitPath);
    }

    private static string? ReadArgument(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == ArgumentName && i + 1 < args.Length)
            {
                return args[i + 1];
            }

            if (args[i].StartsWith(InlinePrefix, StringComparison.Ordinal))
            {
                return args[i][InlinePrefix.Length..];
            }
        }

        return null;
    }
}
