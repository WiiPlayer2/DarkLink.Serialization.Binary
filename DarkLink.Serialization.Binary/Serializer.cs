namespace DarkLink.Serialization.Binary;

public static class Serializer
{
    public static Serializer<T> For<T>(Model<T> model) => new();

    public static Serializer<T> For<T>(ReadOnlyModel<T> model) => new();
}

public class Serializer<T>
{
    public byte[] Serialize(T value) => [];
}