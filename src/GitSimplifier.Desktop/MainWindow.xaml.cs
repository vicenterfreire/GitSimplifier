using Microsoft.AspNetCore.Components.WebView;
using Microsoft.Web.WebView2.Core;
using System.Windows;

namespace GitSimplifier.Desktop;

public partial class MainWindow : Window
{
    private bool _webViewEventsAttached;

    public MainWindow()
    {
        InitializeComponent();
        AppLog.Info($"MainWindow created. HostPage={WebView.HostPage} StartPath={WebView.StartPath}");
        Loaded += OnLoaded;
        ContentRendered += OnContentRendered;
        Closed += OnClosed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
        => AppLog.Info("MainWindow loaded.");

    private void OnContentRendered(object? sender, EventArgs e)
        => AppLog.Info("MainWindow content rendered.");

    private void OnClosed(object? sender, EventArgs e)
        => AppLog.Info("MainWindow closed.");

    private void OnBlazorWebViewInitializing(object? sender, BlazorWebViewInitializingEventArgs e)
        => AppLog.Info("BlazorWebView initializing.");

    private void OnBlazorWebViewInitialized(object? sender, BlazorWebViewInitializedEventArgs e)
    {
        AppLog.Info($"BlazorWebView initialized. WebView={e.WebView?.GetType().FullName ?? "<null>"}");

        if (_webViewEventsAttached || e.WebView is not Microsoft.Web.WebView2.Wpf.WebView2 webView)
        {
            return;
        }

        webView.CoreWebView2InitializationCompleted += OnCoreWebView2InitializationCompleted;
        webView.NavigationStarting += OnNavigationStarting;
        webView.NavigationCompleted += OnNavigationCompleted;
        webView.WebMessageReceived += OnWebMessageReceived;
        _webViewEventsAttached = true;

        if (webView.CoreWebView2 is not null)
        {
            AttachCoreEvents(webView.CoreWebView2);
        }
    }

    private void OnUrlLoading(object? sender, UrlLoadingEventArgs e)
        => AppLog.Info($"UrlLoading: Url={e.Url} Strategy={e.UrlLoadingStrategy}");

    private void OnCoreWebView2InitializationCompleted(object? sender, CoreWebView2InitializationCompletedEventArgs e)
    {
        AppLog.Info($"CoreWebView2 initialization completed. Success={e.IsSuccess} Error={e.InitializationException?.Message ?? "<none>"}");

        if (sender is Microsoft.Web.WebView2.Wpf.WebView2 webView && webView.CoreWebView2 is not null)
        {
            AttachCoreEvents(webView.CoreWebView2);
        }
    }

    private void AttachCoreEvents(CoreWebView2 core)
    {
        core.ProcessFailed -= OnProcessFailed;
        core.ProcessFailed += OnProcessFailed;
        core.DOMContentLoaded -= OnDOMContentLoaded;
        core.DOMContentLoaded += OnDOMContentLoaded;
        AppLog.Info($"CoreWebView2 attached. Source={core.Source}");
    }

    private void OnNavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        => AppLog.Info($"Navigation starting. Uri={e.Uri} IsUserInitiated={e.IsUserInitiated}");

    private void OnNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        => AppLog.Info($"Navigation completed. Success={e.IsSuccess} Status={e.HttpStatusCode} Error={e.WebErrorStatus}");

    private void OnDOMContentLoaded(object? sender, CoreWebView2DOMContentLoadedEventArgs e)
        => AppLog.Info($"DOMContentLoaded. NavigationId={e.NavigationId}");

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        => AppLog.Info($"WebMessage received. Source={e.Source}");

    private void OnProcessFailed(object? sender, CoreWebView2ProcessFailedEventArgs e)
        => AppLog.Error($"WebView2 process failed. Kind={e.ProcessFailedKind} Reason={e.Reason} Description={e.ProcessDescription}");
}
