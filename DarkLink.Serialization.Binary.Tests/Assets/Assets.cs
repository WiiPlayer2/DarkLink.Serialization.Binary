using System.Reflection;

namespace DarkLink.Serialization.Binary.Tests.Assets;

public static class Assets
{
    public static Stream SimpleZip() =>
        typeof(Assets).Assembly.GetManifestResourceStream(typeof(Assets), "simple.zip")!;
}