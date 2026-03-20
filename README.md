# Mapperly vs serialization/deserialization vs manual mapping benchmarking

## Benchmarking Results

```
BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.3 LTS (Noble Numbat)
AMD EPYC 7763 2.91GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.102
  [Host]     : .NET 9.0.13 (9.0.13, 9.0.1326.6317), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.13 (9.0.13, 9.0.1326.6317), X64 RyuJIT x86-64-v3
```

| Method                                       | Mean        | Error     | StdDev    | Gen0   | Gen1   | Allocated |
|--------------------------------------------- |------------:|----------:|----------:|-------:|-------:|----------:|
| Mapperly                                     |    36.38 ns |  0.264 ns |  0.247 ns | 0.0057 |      - |      96 B |
| MapperlyDeepCloning                          |   291.30 ns |  1.878 ns |  1.757 ns | 0.0367 |      - |     616 B |
| SerializeDeserializeJsonSerialize            | 7,584.22 ns | 44.284 ns | 41.423 ns | 0.7629 | 0.0076 |   12864 B |
| SerializeDeserializeJsonSerializeToUtf8Bytes | 7,025.71 ns | 31.934 ns | 29.871 ns | 0.6332 |      - |   10608 B |
| ManualMapping                                |    36.52 ns |  0.220 ns |  0.206 ns | 0.0057 |      - |      96 B |

## Caveats

- Benchmarks were run in a cloud agent (GitHub Actions / Codespaces environment), which may introduce variability due to shared infrastructure, CPU throttling, and non-deterministic scheduling. Results may differ from dedicated hardware.
- The cloud agent used was a virtualized AMD EPYC 7763 with 1 CPU, 4 logical and 2 physical cores. Performance characteristics (e.g., cache sizes, memory bandwidth) differ from typical developer or server hardware.
- BenchmarkDotNet uses process isolation and multiple iterations to minimize noise, but cloud environments can still exhibit higher variance than bare-metal machines.
- Results reflect .NET 9 on Linux. Different runtimes, operating systems, or .NET versions may produce different results.

## Prompt

````
Create a C# BenchmarkDotNet project comparing the Mapperly NuGet package vs serialization/deserialization vs manual mapping.

## Setup 

- Create 2 test classes, SourceModel and DestinationModel, to use when mapping data.
- The test classes must contain the same exact properties.
- Use 5 string properties and 5 arrays of strings. Each array should each contain 10 string items.
- All string values, including array items, should be assigned GUID values.
- Ensure only the actual mapping calls are included in the benchmark -- perform all necessary setup before the benchmark itself begins.

## Benchmark building instructions

- Create the C# benchmarking code.
- Include allocations in the benchmarking.
- Ensure the benchmarking is built for reliable results.
  - Release build
  - Anything else necessary for reliable results
- Run benchmarking in the cloud agent.

## README.md specific instructions

- Include benchmarking results as markdown in README.md.
- Include any caveats to benchmarking in the cloud agent in README.md.
- Include this entire exact prompt in README.md as a code block, make it somewhere below the benchmarking results and any caveats.
- Update the README.md title to be "Mapperly vs serialization/deserialization vs manual mapping benchmarking".
- Include basic repository license information at the end of README.md.

## Benchmark: Mapperly

```csharp
// Setup
[Mapper(
    PropertyNameMappingStrategy = PropertyNameMappingStrategy.CaseInsensitive,
    RequiredMappingStrategy = RequiredMappingStrategy.None)]
public static partial class MyMapper
{
    public static partial DestinationModel Map(SourceModel source);
}

// Benchmark
var destination = MyMapper.Map(source);
```

## Benchmark: Mapperly with UseDeepCloning = true

```csharp
// Setup
[Mapper(
    PropertyNameMappingStrategy = PropertyNameMappingStrategy.CaseInsensitive,
    RequiredMappingStrategy = RequiredMappingStrategy.None,
    UseDeepCloning = true)]
public static partial class MyMapper
{
    public static partial DestinationModel Map(SourceModel source);
}

// Benchmark
var destination = MyMapper.Map(source);
```

## Benchmark: Serialization/deserialization using System.Text.Json JsonSerializer.Serialize

```csharp
// Setup
private static readonly JsonSerializerOptions options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    IncludeFields = true
};
        
// Benchmark
var serialized = JsonSerializer.Serialize(source);
var destination =  JsonSerializer.Deserialize<DestinationModel>(serialized, options);
```

## Benchmark: Serialization/deserialization using System.Text.Json JsonSerializer.SerializeToUtf8Bytes

```csharp
// Setup
private static readonly JsonSerializerOptions options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    IncludeFields = true
};
        
// Benchmark
var utf8Bytes = JsonSerializer.SerializeToUtf8Bytes(source, source.GetType(), options);
var destination = JsonSerializer.Deserialize<DestinationModel>(utf8Bytes, options);
```

## Benchmark: Manual mapping

Manually map the string properties and string array values. Use reference copy, don't clone when not necessary.
````

## License

This repository is licensed under the [MIT License](LICENSE).
