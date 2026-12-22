namespace MemoryPack.Tests;

public class DeserializeOnlyArrayTest
{
    // UTF-16 payload for a one-element Item[] whose Name is "A".
    // Bytes are embedded so the test never constructs or serializes Item first.
    static readonly byte[] ItemArrayPayload = [1, 0, 0, 0, 1, 1, 0, 0, 0, 65, 0];
    static readonly byte[] ItemPayload = [1, 1, 0, 0, 0, 65, 0];
    static readonly byte[] JaggedItemArrayPayload = [1, 0, 0, 0, 1, 0, 0, 0, 1, 1, 0, 0, 0, 65, 0];
    static readonly byte[] EmptyItemArrayPayload = [0, 0, 0, 0];

    [Fact]
    public void DeserializeItemArrayWithoutPriorConstruction()
    {
        var result = MemoryPackSerializer.Deserialize<DeserializeOnlyItem[]>(ItemArrayPayload);

        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result![0].Name.Should().Be("A");
    }

    [Fact]
    public void DeserializeItemWithoutPriorConstruction()
    {
        var result = MemoryPackSerializer.Deserialize<DeserializeOnlyItem>(ItemPayload);

        result.Should().NotBeNull();
        result!.Name.Should().Be("A");
    }

    [Fact]
    public void DeserializeJaggedItemArrayWithoutPriorConstruction()
    {
        var result = MemoryPackSerializer.Deserialize<DeserializeOnlyItem[][]>(JaggedItemArrayPayload);

        result.Should().NotBeNull();
        result!.Should().HaveCount(1);
        result![0].Should().HaveCount(1);
        result[0][0].Name.Should().Be("A");
    }

    [Fact]
    public void DeserializeEmptyItemArray()
    {
        var result = MemoryPackSerializer.Deserialize<DeserializeOnlyItem[]>(EmptyItemArrayPayload);

        result.Should().NotBeNull();
        result!.Should().BeEmpty();
    }
}

[MemoryPackable]
public sealed partial record DeserializeOnlyItem(string Name);
