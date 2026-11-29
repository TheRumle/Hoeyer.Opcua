using System.Diagnostics.CodeAnalysis;
using Hoeyer.OpcUa.Compiletime.Test.Fixtures.EntityDefinitions;

namespace Hoeyer.OpcUa.Compiletime.Test.Fixtures.Generators;

[SuppressMessage("Design", "S3993", Justification = "TUnits' attributeusage must not and cannot be overwritten.")]
public sealed class UnsupportedTypesSourceCodeGeneratorAttribute : DataSourceGeneratorAttribute<EntitySourceCode>
{
    protected override IEnumerable<Func<EntitySourceCode>> GenerateDataSources(
        DataGeneratorMetadata dataGeneratorMetadata)
    {
        return EntitySourceCodeDefinitions.UnsupportedTypes.OrderBy(e => e.Type)
            .Select(source => (Func<EntitySourceCode>)(() => source));
    }
}