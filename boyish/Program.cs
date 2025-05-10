using System.Diagnostics;
using boyish;
using Reloaded.Injector;

const string boiiiBaseUrl = "https://bo3.ezz.lol/boiii";
var boiiiPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "boiii");

var warnings = false;

foreach (var file in JsonLoader.LoadFileEntries(EmbeddedResources.GetJson("boiii.json")))
{
    if (file.FilePath is not "boiii.exe")
    {
        if (file.FilePath != null)
        {
            var downloadedFile = Path.Combine(boiiiPath, file.FilePath);
            if (!File.Exists(downloadedFile))
            {
                var dirName = Path.GetDirectoryName(downloadedFile);
                if (!string.IsNullOrEmpty(dirName) && !Directory.Exists(dirName))
                    Directory.CreateDirectory(dirName);
                
                Console.WriteLine($"Downloading {file.FilePath}...");
                await FileDownloader.DownloadFileAsync($"{boiiiBaseUrl}/{file.FilePath}", downloadedFile);

                var fi = new FileInfo(downloadedFile);

                if (fi.Length != file.Size)
                {
                    Console.WriteLine(
                        $"WARNING: {file.FilePath} does not have the same file size as mentioned! Mentioned: {file.Size}, Current: {fi.Length}");
                    warnings = true;
                }

                var hash = FileDownloader.GetFileSha1(downloadedFile);
                if (hash != file.Sha1)
                {
                    Console.WriteLine(
                        $"WARNING: {file.FilePath} does not have the same hash as mentioned! Mentioned: {file.Sha1}, Current: {hash}");
                    warnings = true;
                }
            }
        }
    }
}

// todo: make this a gui and instead of detected warnings then ask the user to resort to the local downloaded files in case ezz boiii ever gets taken down or anything like that.

if (warnings)
{
    Console.WriteLine("Warnings detected, are you sure you want to proceed? Press enter to continue.");
    Console.ReadLine();
}

var proc = Process.Start("boiii.exe");
using var inj = new Injector(proc);
inj.Inject("gtfomsgbox.dll");