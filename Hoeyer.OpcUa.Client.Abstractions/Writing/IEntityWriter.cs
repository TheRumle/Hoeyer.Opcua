using Opc.Ua;

namespace Hoeyer.OpcUa.Client.Abstractions.Writing;

public interface IEntityWriter;

public interface IEntityWriter<in T> : IEntityWriter
{
    public Task AssignEntityValues(T entity, CancellationToken cancellationToken = default);
    public Task AssignEntityProperties(IEnumerable<(string propertyName, Variant propertyValue)> entityState,
        CancellationToken cancellationToken = default);

    public Task AssignEntityProperties(string propertyName, Variant propertyValue,
        CancellationToken cancellationToken = default)
        => AssignEntityProperties([(propertyName, propertyValue)], cancellationToken);
}