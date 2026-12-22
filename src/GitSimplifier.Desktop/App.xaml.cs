using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.UseCases;
using GitSimplifier.Infrastructure.Git;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Threading;

namespace GitSimplifier.Desktop;

/// <summary>
/// Interaction logic for App.xaml.
/// </summary>
public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        AppLog.Info($"App starting. Args=[{string.Join(", ", e.Args)}] CWD={Environment.CurrentDirectory} Log={AppLog.PathOnDisk}");

        var services = new ServiceCollection();
        services.AddWpfBlazorWebView();

        var startupRepository = RepositoryPathResolver.Resolve(e.Args);
        AppLog.Info($"Startup repository: {startupRepository.Path} (explicit={startupRepository.IsExplicitPath})");
        services.AddSingleton(startupRepository);
        services.AddSingleton<IFolderPicker, WpfFolderPicker>();
        services.AddSingleton<IWorkspaceStore, JsonWorkspaceStore>();

        services.AddSingleton<IGitRepository, GitCliRepository>();
        services.AddSingleton<IsGitRepositoryUseCase>();
        services.AddSingleton<GetBranchesUseCase>();
        services.AddSingleton<GetCommitsUseCase>();
        services.AddSingleton<CommitUseCase>();
        services.AddSingleton<MergeUseCase>();
        services.AddSingleton<CheckoutUseCase>();
        services.AddSingleton<PullUseCase>();
        services.AddSingleton<PushUseCase>();
        services.AddSingleton<DiffUseCase>();
        services.AddSingleton<CreateBranchUseCase>();
        services.AddSingleton<FetchUseCase>();

        Resources.Add("services", services.BuildServiceProvider());

        base.OnStartup(e);

        try
        {
            new MainWindow().Show();
            AppLog.Info("Main window shown.");
        }
        catch (Exception ex)
        {
            AppLog.Error("Failed to create or show main window.", ex);
            throw;
        }
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        => AppLog.Error("Dispatcher unhandled exception.", e.Exception);

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        => AppLog.Error("AppDomain unhandled exception.", e.ExceptionObject as Exception);

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        AppLog.Error("Unobserved task exception.", e.Exception);
        e.SetObserved();
    }
}
