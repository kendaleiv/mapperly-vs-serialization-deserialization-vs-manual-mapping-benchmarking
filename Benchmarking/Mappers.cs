using Riok.Mapperly.Abstractions;

namespace Benchmarking;

[Mapper(
    PropertyNameMappingStrategy = PropertyNameMappingStrategy.CaseInsensitive,
    RequiredMappingStrategy = RequiredMappingStrategy.None)]
public static partial class MyMapper
{
    public static partial DestinationModel Map(SourceModel source);
}

[Mapper(
    PropertyNameMappingStrategy = PropertyNameMappingStrategy.CaseInsensitive,
    RequiredMappingStrategy = RequiredMappingStrategy.None,
    UseDeepCloning = true)]
public static partial class MyMapperDeepCloning
{
    public static partial DestinationModel Map(SourceModel source);
}
