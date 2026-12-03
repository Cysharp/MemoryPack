#if NET7_0_OR_GREATER

using Microsoft.CodeAnalysis;
using System.Linq;

namespace MemoryPack.Tests;

public partial class GeneratorDiagnosticsTest
{
    const string CollisionModels = """
using MemoryPack;

namespace CollisionTest
{
    // Application types whose unqualified names collide with MemoryPack runtime types.
    public class MemoryPackReader { }
    public class MemoryPackWriter { }
    public class MemoryPackWriter<T> { }
    public class MemoryPackFormatter<T> { }

    [MemoryPackable]
    public partial record struct Data(byte[] Payload);

    [MemoryPackable(GenerateType.VersionTolerant)]
    public partial class Versioned
    {
        [MemoryPackOrder(0)]
        public int Id { get; set; }
    }

    [MemoryPackable]
    [MemoryPackUnion(0, typeof(UnionA))]
    public partial interface IUnion { }

    [MemoryPackable]
    public partial class UnionA : IUnion
    {
        public int X { get; set; }
    }
}
""";

    static string[] CompileErrors(string code, string[]? symbols = null)
    {
        var (compilation, _) = CSharpGeneratorRunner.RunGenerator(code, symbols);
        return compilation.GetDiagnostics()
            .Where(x => x.Severity == DiagnosticSeverity.Error)
            .Select(x => x.Id + ": " + x.GetMessage())
            .ToArray();
    }

    [Fact]
    public void GeneratedSignaturesDoNotBindToApplicationTypesWithTheSameName()
    {
        var errors = CompileErrors(CollisionModels);
        errors.Should().BeEmpty();
    }

    [Fact]
    public void GeneratedSignaturesAreGloballyQualifiedOnNetStandard()
    {
        // The test compilation references the net8.0 MemoryPack.Core contract, so
        // netstandard-shaped generated methods cannot be compiled end-to-end here.
        // Check that the emitted signatures use global-qualified runtime types.
        var (compilation, _) = CSharpGeneratorRunner.RunGenerator(CollisionModels, NetStandardSymbols);
        var generated = string.Join("\n", compilation.SyntaxTrees
            .Where(x => x.FilePath.Contains("g.cs"))
            .Select(x => x.ToString()));

        generated.Should().Contain("global::MemoryPack.MemoryPackReader");
        generated.Should().Contain("global::MemoryPack.MemoryPackWriter");
        generated.Should().Contain("global::MemoryPack.MemoryPackFormatter<");
        generated.Should().NotContain("Deserialize(ref MemoryPackReader");
        generated.Should().NotContain("Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter>");
    }
}

#endif
