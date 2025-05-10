using System.Text.Json;
using System.Text.Json.Serialization;

namespace boyish;

public class FileEntry
{
    [JsonPropertyName("0")]
    public string? FilePath { get; set; }

    [JsonPropertyName("1")]
    public int Size { get; set; }

    [JsonPropertyName("2")]
    public string? Sha1 { get; set; }
}

public static class JsonLoader
{
    public static List<FileEntry> LoadFileEntries(string json)
    {
        var raw = JsonSerializer.Deserialize<List<List<JsonElement>>>(json);

        return (from arr in raw
                where arr.Count == 3
                select new FileEntry
                    { FilePath = arr[0].GetString(), Size = arr[1].GetInt32(), Sha1 = arr[2].GetString() })
            .ToList();
    }
}