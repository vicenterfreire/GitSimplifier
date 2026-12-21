using System.IO;

namespace GitSimplifier.Desktop;

public static class RepositoryPathResolver
{
    private const string ArgumentName = "--repo";
    private const string InlinePrefix = ArgumentName + "=";

    public static string Resolve(string[] args)
    {
        var configuredPath = ReadArgument(args);

        var path = string.IsNullOrWhiteSpace(configuredPath)
            ? Environment.CurrentDirectory
            : configuredPath;

        return Path.GetFullPath(path);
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
