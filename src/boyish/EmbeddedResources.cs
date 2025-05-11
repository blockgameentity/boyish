using System.Reflection;

namespace boyish;

public static class EmbeddedResources
{
    /// <summary>
    /// Gets the json content of the specified resource
    /// </summary>
    /// <param name="resourceName">The namespace is already applied, so no need to mention it</param>
    /// <returns>The json content of the specified resource</returns>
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