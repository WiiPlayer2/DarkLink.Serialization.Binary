namespace DarkLink.Serialization.Binary;

public static class Deserializer
{
    public static Deserializer<T> For<T>(Model<T> model) => new(model);
}

public class Deserializer<T>(Model<T> model)
{
    public T Deserialize(byte[] data)
    {
        return model.Initializer();
    }
    
    public T Deserialize(T data)
    {
        return data;
    }
}