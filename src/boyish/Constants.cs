namespace boyish;

public abstract class Constants
{
    public static readonly string WorkFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "boyish");

    public abstract class Boiii
    {
        public const string BaseUrl = "https://bo3.ezz.lol/boiii";
        public static readonly string DirPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "boiii");
    }
    
    public abstract class WebView
    {
        public static readonly string AppPath = Path.Combine(WorkFolder, "app");
        public const string InitialUrl = "http://app/index.html";
    }
}