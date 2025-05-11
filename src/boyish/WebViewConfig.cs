using System.Drawing;
using EdgeSharp.Core.Defaults;
using EdgeSharp.Core.Infrastructure;
using JetBrains.Annotations;

namespace boyish;

[UsedImplicitly]
internal class WebViewConfig : Configuration
{
    private const bool IsDev = false;

    public WebViewConfig()
    {
        var hostToFolderscheme = new UrlScheme("http", "app", Constants.WebView.AppPath, UrlSchemeType.HostToFolder);
        UrlSchemes.Add(hostToFolderscheme);

        StartUrl = Constants.WebView.InitialUrl;

        WindowOptions.Borderless = false;
        WindowOptions.NoResize = !IsDev;
        WindowOptions.StartCentered = true;
        WindowOptions.MaximumSize = new Size(400, 200);

        WebView2CreationOptions.UserDataFolder = Constants.WorkFolder;
        WebView2CreationOptions.AreDefaultContextMenusEnabled = IsDev;
    }
}