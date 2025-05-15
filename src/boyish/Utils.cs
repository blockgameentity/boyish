using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Blake3;
using RestSharp;

namespace boyish;

public class FileEntry
{
    [JsonPropertyName("0")]
    public required string FilePath { get; init; }

    [JsonPropertyName("1")]
    public int Size { get; init; }

    [JsonPropertyName("2")]
    public required Hash Blake3 { get; init; }
}

public static class Utils
{
    public static async Task DownloadFileAsync(string url, string outputPath)
    {
        var client = new RestClient();
        var request = new RestRequest(url);

        var response = await client.ExecuteAsync(request);

        if (!response.IsSuccessful)
        {
            throw new Exception($"Failed to download file. Status code: {response.StatusCode}");
        }

        if (response.RawBytes != null)
            await File.WriteAllBytesAsync(outputPath, response.RawBytes);
    }
    
    public static Hash HashFile(string filePath)
    {
        using var hasher = Hasher.New();
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            var buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                hasher.Update(buffer.AsSpan(0, bytesRead));
            }
        }
        return hasher.Finalize();
    }
    
    public static Hash HashMemory(Memory<byte> data)
    {
        using var hasher = Hasher.New();
        hasher.Update(data.Span);
        return hasher.Finalize();
    }
    
    public static List<FileEntry>? LoadFileEntries(string json)
    {
        var raw = JsonSerializer.Deserialize<List<List<JsonElement>>>(json);

        return raw?.Where(arr => arr.Count == 3)
            .Select(arr => new FileEntry
            {
                FilePath = arr[0].GetString()!, Size = arr[1].GetInt32(), Blake3 = arr[2].ToHash()
            })
            .ToList();
    }
}