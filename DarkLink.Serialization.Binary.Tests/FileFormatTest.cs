using AwesomeAssertions;
using AwesomeAssertions.Execution;

namespace DarkLink.Serialization.Binary.Tests;

[TestClass]
public class FileFormatTest
{
    [TestMethod]
    public async Task TODO()
    {
        // Arrange
        await using var zip = Assets.Assets.SimpleZip();
        var format =
                from magic in ParseFormat.Constant([0x50, 0x4B, 0x03, 0x04])
                from minimumVersion in ParseFormat.UInt16()
                select new Zip(minimumVersion);

        // Act
        var result = await format.Parse(zip, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(new Zip(10));
    }

    [TestMethod]
    public async Task TODO2()
    {
        // Arrange
        byte[] buffer = [0xDE, 0xAD, 0xBE, 0xEF];
        await using var data = new MemoryStream(buffer);
        data.Position = 0;
        var format = ParseFormat.Constant(buffer);

        // Act
        var fn = () => format.Parse(data, CancellationToken.None);

        // Assert
        await fn.Should().NotThrowAsync();
    }

    [TestMethod]
    public async Task TODO3()
    {
        // Arrange
        await using var data = new MemoryStream([0xDE, 0xAD, 0xBE, 0xEF]);
        data.Position = 0;
        var format = ParseFormat.Constant([0xDE, 0xAD, 0xCA, 0xFE]);

        // Act
        var fn = () => format.Parse(data, CancellationToken.None);

        // Assert
        await fn.Should().ThrowAsync<Exception>();
    }

    [TestMethod]
    public async Task TODO4()
    {
        // Arrange
        await using var data = new MemoryStream([0x0B, 0x00]);
        data.Position = 0;
        var format = ParseFormat.UInt16();

        // Act
        var result = await format.Parse(data, CancellationToken.None);

        // Assert
        result.Should().Be(11);
    }

    [TestMethod]
    public async Task TODO5()
    {
        // Arrange
        await using var data = new MemoryStream([0xAB, 0xCD, 0x0C, 0x00]);
        data.Position = 0;
        var format =
            from _ in ParseFormat.Constant([0xAB, 0xCD])
            from value in ParseFormat.UInt16()
            select value;

        // Act
        var result = await format.Parse(data, CancellationToken.None);

        // Assert
        result.Should().Be(12);
    }

    [TestMethod]
    public async Task TODO_compose()
    {
        // Arrange
        byte[] expected = [0xDE, 0xAD, 0xBE, 0xEF];
        await using var data = new MemoryStream();
        var format = ComposeFormat.Constant<Unit>(expected);

        // Act
        await format.Compose(data, default, CancellationToken.None);

        // Assert
        data.ToArray().Should().Equal(expected);
    }

    [TestMethod]
    public async Task TODO_compose2()
    {
        // Arrange
        byte[] expected = [0x0B, 0x00];
        await using var data = new MemoryStream();
        var format = ComposeFormat.UInt16<ushort>(x => x);

        // Act
        await format.Compose<ushort, ushort>(data, 11, CancellationToken.None);

        // Assert
        data.ToArray().Should().Equal(expected);
    }

    [TestMethod]
    public async Task TODO_compose3()
    {
        // Arrange
        byte[] expected = [0xAB, 0xCD, 0x0C, 0x00];
        await using var data = new MemoryStream();
        var format =
            from _10 in ComposeFormat.New<ushort>()
            from _20 in ComposeFormat.Constant<ushort>([0xAB, 0xCD])
            from _30 in ComposeFormat.UInt16<ushort>(x => x)
            select default(Unit);

        // Act
        await format.Compose<ushort, Unit>(data, 12, CancellationToken.None);

        // Assert
        data.ToArray().Should().Equal(expected);
    }
}

public record Zip(ushort MinimumVersion);

public delegate Task<T> ParseFn<T>(Stream stream, CancellationToken cancellationToken = default);

public record ParseFormat<T>(ParseFn<T> Fn);

public readonly struct Unit;

public static class ParseFormat
{
    public static Task<T> Parse<T>(this ParseFormat<T> parseFormat, Stream stream,
        CancellationToken cancellationToken = default) => parseFormat.Fn(stream, cancellationToken);

    public static ParseFormat<Unit> Constant(IReadOnlyList<byte> data) => new(async (stream, cancellationToken) =>
    {
        var buffer = new byte[data.Count];
        await stream.ReadExactlyAsync(buffer, cancellationToken);
        if (!buffer.SequenceEqual(data))
            throw new Exception();
        return default;
    });

    public static ParseFormat<ushort> UInt16() => new(async (stream, cancellationToken) =>
    {
        var buffer = new byte[2];
        await stream.ReadExactlyAsync(buffer, cancellationToken);
        return BitConverter.ToUInt16(buffer);
    });

    public static ParseFormat<TResult> SelectMany<T, T2, TResult>(this ParseFormat<T> parseFormat,
        Func<T, ParseFormat<T2>> fn, Func<T, T2, TResult> selector) =>
        new(async (stream, cancellationToken) =>
        {
            var value = await parseFormat.Parse(stream, cancellationToken);
            var value2 = await fn(value).Parse(stream, cancellationToken);
            var value3 = selector(value, value2);
            return value3;
        });
}

public record ComposeFormat<T, T2>(IReadOnlyList<byte> Data);

public static class ComposeFormat
{
    public static ComposeFormat<T, T> New<T>() => new([]);
    
    public static ComposeFormat<T, Unit> Constant<T>(IReadOnlyList<byte> data) => new(data);

    public static ComposeFormat<T, ushort> UInt16<T>(Func<T, ushort> selector) => new([0x0B, 0x00]);

    public static async Task Compose<T, T2>(this ComposeFormat<T, T2> format, Stream stream, T value,
        CancellationToken cancellationToken = default)
    {
        await stream.WriteAsync(format.Data.ToArray(), cancellationToken);
    }

    public static ComposeFormat<T, Unit> SelectMany<T, T2, TResult>(this ComposeFormat<T, T2> parseFormat,
        Func<T, ComposeFormat<T, T2>> fn, Func<T, T2, TResult> selector) => throw new NotImplementedException();
}