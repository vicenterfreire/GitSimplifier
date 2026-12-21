using GitSimplifier.Application.Abstractions;
using GitSimplifier.Application.UseCases;
using GitSimplifier.Infrastructure.Git;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace GitSimplifier.Desktop;

/// <summary>
/// Interaction logic for App.xaml.
/// </summary>
public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        services.AddWpfBlazorWebView();

        var repositoryPath = RepositoryPathResolver.Resolve(e.Args);
        services.AddSingleton(new SelectedRepository(repositoryPath));
        services.AddSingleton<IFolderPicker, WpfFolderPicker>();
        services.AddSingleton<IWorkspaceStore, JsonWorkspaceStore>();

        services.AddSingleton<IGitRepository, GitCliRepository>();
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

        new MainWindow().Show();
    }
}
