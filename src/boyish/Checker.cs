using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Lunar;
using Lunar.SymbolResolution;

namespace boyish;

public static class Checker
{
    private static async Task EnsureBoiiiFiles()
    {
        var warnings = false;

        foreach (var file in Utils.LoadFileEntries(EmbeddedResources.GetJson("boiii.json"))!)
        {
            var downloadedFile = Path.Combine(Constants.Boiii.DirPath, file.FilePath);
            if (File.Exists(downloadedFile)) continue;
            var dirName = Path.GetDirectoryName(downloadedFile);
            if (!string.IsNullOrEmpty(dirName) && !Directory.Exists(dirName))
                Directory.CreateDirectory(dirName);
                
            Console.WriteLine($"Downloading {file.FilePath}...");
            await Utils.DownloadFileAsync($"{Constants.Boiii.BaseUrl}/{file.FilePath}", downloadedFile);

            var fi = new FileInfo(downloadedFile);

            if (fi.Length != file.Size)
            {
                Console.WriteLine(
                    $"WARNING: {file.FilePath} does not have the same file size as mentioned! Mentioned: {file.Size}, Current: {fi.Length}");
                warnings = true;
            }

            var hash = Utils.HashFile(downloadedFile);
            if (hash == file.Blake3) continue;
            Console.WriteLine(
                    $"WARNING: {file.FilePath} does not have the same hash as mentioned! Mentioned: {file.Blake3}, Current: {hash}");
                warnings = true;
        }
        
        // todo: make this a gui and instead of detected warnings then ask the user to resort to the local downloaded files in case ezz boiii ever gets taken down or anything like that.

        if (warnings)
        {
            Console.WriteLine("Warnings detected, are you sure you want to proceed? Press enter to continue.");
            Console.ReadLine();
        }
    }

    private static void EnsureBoiiiBinary(Memory<byte> binaryArray)
    {
        if (!File.Exists("boiii.exe"))
        {
            File.WriteAllBytes("boiii.exe", binaryArray.ToArray());
        }

        if (!File.Exists("boiii.exe") ||
            Utils.HashFile("boiii.exe") == Utils.HashMemory(binaryArray)) return;
        File.Delete("boiii.exe");
        File.WriteAllBytes("boiii.exe", binaryArray.ToArray());
    }

    public static void EnsureAppFiles()
    {
        if (!Directory.Exists(Constants.WebView.AppPath))
            Directory.CreateDirectory(Constants.WebView.AppPath);

        if (File.Exists(Path.Combine(Constants.WebView.AppPath, "index.html"))) return;
        var appZip = EmbeddedResources.GetMemoryBytes("app.zip");
        var appZipPath = Path.Combine(Constants.WorkFolder, "app.zip");
            
        File.WriteAllBytes(appZipPath, appZip.ToArray());
        ZipFile.ExtractToDirectory(appZipPath, Constants.WebView.AppPath);
        File.Delete(appZipPath);
    }

    public static async Task Finalize()
    {
        await EnsureBoiiiFiles();

        SymbolDownloader.FindOrDownloadNtdllSymbols(Architecture.X64);

        var binaryArray = EmbeddedResources.GetMemoryBytes("boiii.exe");

        EnsureBoiiiBinary(binaryArray);

        var proc = Process.Start("boiii.exe");
        var mapper = new LibraryMapper(proc, EmbeddedResources.GetMemoryBytes("gtfomsgbox.dll"));

        mapper.MapLibrary();
    }
}