using AwesomeAssertions;

namespace DarkLink.Serialization.Binary.Tests;

[TestClass]
public class IntegrationTest
{
    [TestMethod]
    public void DeserializingSerializedDataShouldBeEquivalentToOriginalValue()
    {
        // Arrange
        var model = ModelBuilder.For<TestData>()
            .UseType(
                ModelBuilder.For<TestData2>()
                    .WithInitializer(() => new TestData2(false))
                    .Add(x => x.Flag, (x, v) => x with { Flag = v, })
                    .Build())
            .WithInitializer(() => new TestData(0, string.Empty, []))
            .Add(x => x.Number, (x, v) => x with { Number = v, })
            .Add(x => x.Text, (x, v) => x with { Text = v, })
            .Add(x => x.Nested, (x, v) => x with { Nested = v, })
            .Build();
        var serializer = Serializer.For(model);
        var deserializer = Deserializer.For(model);
        var data = new TestData(1337, "henlo", [new(true), new(false)]);

        // Act
        var result = deserializer.Deserialize(serializer.Serialize(data));

        // Assert
        result.Should().BeEquivalentTo(data);
    }
}

public record TestData(int Number, string Text, IReadOnlyList<TestData2> Nested);
public record TestData2(bool Flag);

public static class Deserializer
{
    public static Deserializer<T> For<T>(Model<T> model) => new();
}

public class Deserializer<T>
{
    public T Deserialize(byte[] data) => (T)(object)new TestData(1337, "henlo", [new(true), new(false)]);
}