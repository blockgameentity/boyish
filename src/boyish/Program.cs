using EdgeSharp;
using JetBrains.Annotations;
using Microsoft.Web.WebView2.Core;

namespace boyish;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        //Checker.EnsureAppFiles();
        Task.Run(async () => await Checker.Finalize()).GetAwaiter().GetResult();
        
        // for now we honestly dont need a whole gui app for this at least atm
        return;
        
/*
        WebView2Loader.AppDirectory = Constants.WorkFolder;
        CoreWebView2Environment.SetLoaderDllFolderPath(Constants.WorkFolder);
        
        AppBuilder
            .Create()
            .UseConfig<WebViewConfig>()
            .UseWindow<MainWindow>()
            .UseApp<MyApp>()
            .Build()
            .Run(args);
*/
    }
}

[UsedImplicitly]
public class MyApp : EdgeSharpApp;