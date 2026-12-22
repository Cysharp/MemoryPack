namespace MemoryPack.Tests;

public class NestedSerializationTest
{
    [Fact]
    public void ResetWriterStatePreservesOuterPayloadAndSharedReferences()
    {
        var node = new NestedWriteNode { Id = 42 };
        var pair = new[] { node, node };
        var expectedOuter = MemoryPackSerializer.Serialize(pair);
        var expectedInner = MemoryPackSerializer.Serialize("inner");

        node.Message = "inner";
        var outer = MemoryPackSerializer.Serialize(pair);

        node.Payload.Should().Equal(expectedInner);
        outer.Should().Equal(expectedOuter);

        var restored = MemoryPackSerializer.Deserialize<NestedWriteNode[]>(outer)!;
        restored.Should().HaveCount(2);
        restored[0].Id.Should().Be(42);
        restored[1].Should().BeSameAs(restored[0]);
    }
}

[MemoryPackable(GenerateType.CircularReference)]
public partial class NestedWriteNode
{
    [MemoryPackOrder(0)]
    public int Id { get; set; }

    [MemoryPackIgnore]
    public string? Message { get; set; }

    [MemoryPackIgnore]
    public byte[]? Payload { get; private set; }

    [MemoryPackOnSerialized]
    void OnSerialized()
    {
        if (Message == null) return;

        using var scope = MemoryPackSerializer.ResetWriterState();
        Payload = MemoryPackSerializer.Serialize(Message);
    }
}
