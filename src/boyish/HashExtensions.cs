using System.Text.Json;
using Blake3;

namespace boyish;

public static class HashExtensions
{
    public static Hash ToHash(this JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.String)
        {
            throw new ArgumentException("Expected a string representing the hash.");
        }

        var hexString = element.GetString();
        
        if (hexString != null && hexString.Length != 64)
        {
            throw new ArgumentException("Invalid hash string length. Expected 64 characters.");
        }

        var bytes = new byte[32];
        for (var i = 0; i < 32; i++)
        {
            bytes[i] = Convert.ToByte(hexString?.Substring(i * 2, 2), 16);
        }

        var hash = Hash.FromBytes(bytes);
        return hash;
    }
}