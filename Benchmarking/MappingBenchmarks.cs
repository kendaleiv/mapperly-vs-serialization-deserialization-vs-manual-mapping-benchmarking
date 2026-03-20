using BenchmarkDotNet.Attributes;
using System.Text.Json;

namespace Benchmarking;

[MemoryDiagnoser]
public class MappingBenchmarks
{
    private static readonly JsonSerializerOptions options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        IncludeFields = true
    };

    private SourceModel source = null!;

    private static string[] NewGuidArray(int count) =>
        Enumerable.Range(0, count).Select(_ => Guid.NewGuid().ToString()).ToArray();

    [GlobalSetup]
    public void Setup()
    {
        source = new SourceModel
        {
            Property1 = Guid.NewGuid().ToString(),
            Property2 = Guid.NewGuid().ToString(),
            Property3 = Guid.NewGuid().ToString(),
            Property4 = Guid.NewGuid().ToString(),
            Property5 = Guid.NewGuid().ToString(),
            Array1 = NewGuidArray(10),
            Array2 = NewGuidArray(10),
            Array3 = NewGuidArray(10),
            Array4 = NewGuidArray(10),
            Array5 = NewGuidArray(10),
        };
    }

    [Benchmark]
    public DestinationModel Mapperly()
    {
        var destination = MyMapper.Map(source);
        return destination;
    }

    [Benchmark]
    public DestinationModel MapperlyDeepCloning()
    {
        var destination = MyMapperDeepCloning.Map(source);
        return destination;
    }

    [Benchmark]
    public DestinationModel SerializeDeserializeJsonSerialize()
    {
        var serialized = JsonSerializer.Serialize(source);
        var destination = JsonSerializer.Deserialize<DestinationModel>(serialized, options);
        return destination!;
    }

    [Benchmark]
    public DestinationModel SerializeDeserializeJsonSerializeToUtf8Bytes()
    {
        var utf8Bytes = JsonSerializer.SerializeToUtf8Bytes(source, source.GetType(), options);
        var destination = JsonSerializer.Deserialize<DestinationModel>(utf8Bytes, options);
        return destination!;
    }

    [Benchmark]
    public DestinationModel ManualMapping()
    {
        var destination = new DestinationModel
        {
            Property1 = source.Property1,
            Property2 = source.Property2,
            Property3 = source.Property3,
            Property4 = source.Property4,
            Property5 = source.Property5,
            Array1 = source.Array1,
            Array2 = source.Array2,
            Array3 = source.Array3,
            Array4 = source.Array4,
            Array5 = source.Array5,
        };
        return destination;
    }
}
