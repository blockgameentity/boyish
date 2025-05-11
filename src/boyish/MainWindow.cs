using EdgeSharp.Browser;
using JetBrains.Annotations;
using Microsoft.Web.WebView2.Core;

namespace boyish;

[UsedImplicitly]
internal class MainWindow : BrowserWindow
{
    protected override void OnInitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
    {
        base.OnInitializationCompleted(sender, e);
        CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
    }

    private static void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
    }
}