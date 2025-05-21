using System.IO.Compression;

namespace boyish;

public static class Checker
{
    public static async Task EnsureBoiiiFiles()
    {
        var warningsList = new List<string>();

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
                warningsList.Add(
                    $"{file.FilePath} does not have the same file size as mentioned! Mentioned: {file.Size}, Current: {fi.Length}");

            var hash = Utils.HashFile(downloadedFile);
            if (hash == file.Blake3) continue;
            warningsList.Add(
                    $"{file.FilePath} does not have the same hash as mentioned! Mentioned: {file.Blake3}, Current: {hash}");
        }
        
        // TODO: test this
        if (warningsList.Count != 0)
        {
            var assembledWarnings =
                warningsList.Aggregate<string?, string>(null!, (current, warning) => $"{current}\n{warning}");
            var answer = Native.MessageBox(new IntPtr(0), $"Warnings detected: {assembledWarnings}" + "\n" + "Would you like to use the embedded BOIII files instead?", "boyish",
                Native.MB_YESNO | Native.MB_ICONWARNING);

            if (answer == Native.IDYES)
            {
                Directory.Delete(Constants.Boiii.DirPath, true);
                Directory.CreateDirectory(Constants.Boiii.DirPath);
                using var ms = new MemoryStream(EmbeddedResources.GetMemoryBytes("boiii.zip").ToArray());
                ZipFile.ExtractToDirectory(ms, Constants.Boiii.DirPath);
            }
        }
    }

    public static void EnsureBoiiiBinary(Memory<byte> binaryArray)
    {
        if (!File.Exists("boiii.exe"))
            File.WriteAllBytes("boiii.exe", binaryArray.ToArray());

        if (!File.Exists("boiii.exe") ||
            Utils.HashFile("boiii.exe") == Utils.HashMemory(binaryArray)) return;
        File.Delete("boiii.exe");
        File.WriteAllBytes("boiii.exe", binaryArray.ToArray());
    }
}