using System;
using System.Buffers;

namespace MemoryPack.Tests;

public class RegisteredUnmanagedArrayFormatterTest
{
    [Fact]
    public void SerializeAndDeserializeUseRegisteredFormatterForUnmanagedStructArray()
    {
        MemoryPackFormatterProvider.Register(new FlipUnmanagedStructArrayFormatter());

        var source = new UnmanagedStructArrayUnit[] { new UnmanagedStructArrayUnit(33) };

        var bytes = MemoryPackSerializer.Serialize(source);
        BitConverter.ToInt32(bytes, 0).Should().Be(1);
        BitConverter.ToInt32(bytes, 4).Should().Be(32);

        var restored = MemoryPackSerializer.Deserialize<UnmanagedStructArrayUnit[]>(bytes);
        restored.Should().NotBeNull();
        restored![0].Value.Should().Be(33);

        var bufferWriter = new ArrayBufferWriter<byte>();
        MemoryPackSerializer.Serialize(bufferWriter, source);
        var buffered = bufferWriter.WrittenSpan.ToArray();
        BitConverter.ToInt32(buffered, 4).Should().Be(32);
        MemoryPackSerializer.Deserialize<UnmanagedStructArrayUnit[]>(buffered)![0].Value.Should().Be(33);
    }
}

public readonly record struct UnmanagedStructArrayUnit(int Value);

public sealed class FlipUnmanagedStructArrayFormatter : MemoryPackFormatter<UnmanagedStructArrayUnit[]>
{
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref UnmanagedStructArrayUnit[]? value)
    {
        if (value is null)
        {
            writer.WriteNullCollectionHeader();
            return;
        }

        writer.WriteCollectionHeader(value.Length);
        foreach (var item in value)
        {
            writer.WriteUnmanaged(item.Value ^ 1);
        }
    }

    public override void Deserialize(ref MemoryPackReader reader, scoped ref UnmanagedStructArrayUnit[]? value)
    {
        if (!reader.TryReadCollectionHeader(out var count))
        {
            value = null;
            return;
        }

        value = new UnmanagedStructArrayUnit[count];
        for (var i = 0; i < count; i++)
        {
            value[i] = new UnmanagedStructArrayUnit(reader.ReadUnmanaged<int>() ^ 1);
        }
    }
}
