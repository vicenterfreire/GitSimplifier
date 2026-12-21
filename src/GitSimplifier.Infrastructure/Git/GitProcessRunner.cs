using System.ComponentModel;
using System.Diagnostics;

namespace GitSimplifier.Infrastructure.Git;

internal sealed class GitProcessRunner
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    public async Task<GitProcessResult> RunAsync(
        string repositoryPath,
        IReadOnlyList<string> arguments,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "git",
            WorkingDirectory = repositoryPath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = new Process { StartInfo = startInfo };

        try
        {
            if (!process.Start())
            {
                return new GitProcessResult(-1, string.Empty, "Não foi possível iniciar o processo do git.");
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(Timeout);

            try
            {
                var outputTask = process.StandardOutput.ReadToEndAsync(timeoutCts.Token);
                var errorTask = process.StandardError.ReadToEndAsync(timeoutCts.Token);

                await process.WaitForExitAsync(timeoutCts.Token);

                var output = await outputTask;
                var error = await errorTask;

                return new GitProcessResult(process.ExitCode, output, error);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                Kill(process);
                return new GitProcessResult(-1, string.Empty, "Tempo limite atingido ao executar o git.");
            }
        }
        catch (Exception ex) when (ex is Win32Exception
                                   or InvalidOperationException
                                   or DirectoryNotFoundException
                                   or IOException)
        {
            return new GitProcessResult(-1, string.Empty, $"Falha ao executar o git: {ex.Message}");
        }
    }

    private static void Kill(Process process)
    {
        try
        {
            process.Kill(entireProcessTree: true);
        }
        catch
        {
            // O processo pode já ter terminado antes do Kill.
        }
    }
}
