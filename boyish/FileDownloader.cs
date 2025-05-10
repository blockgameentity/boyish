using System.Security.Cryptography;
using System.Text;
using RestSharp;

namespace boyish;

public static class FileDownloader
{
    public static async Task DownloadFileAsync(string url, string outputPath)
    {
        var client = new RestClient();
        var request = new RestRequest(url, Method.Get);

        var response = await client.ExecuteAsync(request);

        if (!response.IsSuccessful)
        {
            throw new Exception($"Failed to download file. Status code: {response.StatusCode}");
        }

        if (response.RawBytes != null)
            await File.WriteAllBytesAsync(outputPath, response.RawBytes);
    }
    
    public static string GetFileSha1(string filePath)
    {
        using var sha1 = SHA1.Create();
        using var stream = File.OpenRead(filePath);
        var hashBytes = sha1.ComputeHash(stream);
        var sb = new StringBuilder(hashBytes.Length * 2);
        foreach (var b in hashBytes)
            sb.Append($"{b:X2}");
        return sb.ToString();
    }
}