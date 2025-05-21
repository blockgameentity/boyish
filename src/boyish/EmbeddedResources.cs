using System.Reflection;

namespace boyish;

public static class EmbeddedResources
{
    public static string GetJson(string resourceName)
    {
        var assembly = Assembly.GetExecutingAssembly();

        using var stream =
            assembly.GetManifestResourceStream($"{typeof(EmbeddedResources).Namespace}.{resourceName}");
        if (stream == null)
            throw new Exception($"Resource {resourceName} not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
    
    public static Memory<byte> GetMemoryBytes(string resourceName)
    {
        var a = Assembly.GetExecutingAssembly();
        using var resFilestream = a.GetManifestResourceStream($"{typeof(EmbeddedResources).Namespace}.{resourceName}");
        if (resFilestream == null) return null;
        var ba = new byte[resFilestream.Length];
        resFilestream.ReadExactly(ba, 0, ba.Length);
        return ba;
    }
}