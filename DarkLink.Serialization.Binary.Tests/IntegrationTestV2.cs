using System.Collections.Immutable;
using AwesomeAssertions;

namespace DarkLink.Serialization.Binary.Tests;

[TestClass]
public class IntegrationTestV2
{
    [TestMethod]
    public void TODO()
    {
        // Arrange
        using var data = new MemoryStream();
        var registry = SerializerRegistry.New()
            .With<byte>(_ => 255);

        // Act
        var result = registry.Get<byte>()(data);

        // Assert
        result.Should().Be(255);
    }
    
    [TestMethod]
    public void TODO2()
    {
        // Arrange
        using var data = new MemoryStream();
        var registry = SerializerRegistry.New()
            .With((t, _) => t.IsArray ? (_, _) => Array.CreateInstance(t.GetElementType()!, 0) : null);

        // Act
        var result = registry.Get<byte[]>()(data);

        // Assert
        result.Should().Equal([]);
    }
}

public record SerializerRegistry(ImmutableList<ValueDeserializerFactory> SerializerFactories)
{
    public static SerializerRegistry New() => new(ImmutableList<ValueDeserializerFactory>.Empty);

    public SerializerRegistry With(ValueDeserializerFactory factory) => this with { SerializerFactories = SerializerFactories.Add(factory), };

    public ValueDeserializer<T> Get<T>()
    {
        var deserializer = SerializerFactories
            .Select(x => x(typeof(T), typeof(None)))
            .First(x => x is not null)!;
        return stream => (T)deserializer(None.Default, stream)!;
    }
}

public static class SerializerRegistryExtension
{
    public static SerializerRegistry With<T>(this SerializerRegistry registry, ValueDeserializer<T> deserializer) =>
        registry.With((t, _) => t == typeof(T) ? (_, stream) => deserializer(stream) : null);
}

public struct None
{
    public static None Default => default;
}

public delegate ValueDeserializer? ValueDeserializerFactory(Type forType, Type inputType);

public delegate object? ValueDeserializer(object? input, Stream? stream);

public delegate T ValueDeserializer<out T>(Stream? stream);

public record DelegateDeserializer<T>(Func<byte[], T> Func) : IValueDeserializer<T>
{
    public T Serialize(byte[] data) => Func(data);
}

public interface IValueDeserializer<T>
{
    T Serialize(byte[] data);
}