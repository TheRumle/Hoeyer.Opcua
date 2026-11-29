using Hoeyer.OpcUa.Client.Abstractions.Writing;
using Hoeyer.OpcUa.Fixtures.Server.Entities;
using Hoeyer.OpcUa.Fixtures.Server.ServerFixture;
using Hoeyer.OpcUa.IntegrationTest.Configuration;
using Hoeyer.OpcUa.Server.Abstractions;
using Hoeyer.OpcUa.Server.Abstractions.NodeManagement;
using Hoeyer.OpcUa.Server.Test;
using Opc.Ua;

namespace Hoeyer.OpcUa.IntegrationTest.Alarm;

[DependsOn<ConfigurationCompatibilityTest>]
[DependsOn<ServerHealthTest>]
[ClassDataSource<RuntimeSelectedServer>(Shared = SharedType.PerTestSession)]
public sealed class AlarmTest(RuntimeSelectedServer fixture)
{
    private readonly IEntityNodeManager _manager = fixture.GetService<IEntityManagerHolder<AlarmTestEntity>>().Manager!;
    private readonly IEntityWriter<AlarmTestEntity> _writer = fixture.GetService<IEntityWriter<AlarmTestEntity>>();
    private readonly IOpcEntityServer _entityServer = fixture.GetService<IOpcEntityServer>();
    private LimitAlarmState _alarm => _manager.ManagedEntity.Select(e => e.PropertyAlarms.First());

    [Test]
    public async Task AlarmActivatesAndDeactivates(CancellationToken token)
    {
        var context = fixture.GetService<IOpcEntityServer>().DefaultContext;

        await WriteAlarmValue(AlarmTestEntity.ALARM_THRESHOLD + 1, token);
        
        await _writer.AssignEntityProperties([(nameof(AlarmTestEntity.Value), new Variant(AlarmTestEntity.ALARM_THRESHOLD))], token);
        await _alarm.ClearChangeMasksAsync(context, true, token);
        await Assert.That(_alarm.ActiveState?.Id?.Value).IsFalse();
        
    }

    [Test]
    public async Task WhenAlarmIsActivated_AlarmStateIsActive(CancellationToken token)
    {
        await WriteAlarmValue(AlarmTestEntity.ALARM_THRESHOLD + 1, token);
        await Assert.That(_alarm.ActiveState!.Id!.Value).IsTrue();
        await WriteAlarmValue(AlarmTestEntity.ALARM_THRESHOLD, token);
        await Assert.That(_alarm.ActiveState.Id.Value).IsFalse();
    }


    private async Task WriteAlarmValue(int value, CancellationToken token)
    {
        _alarm.OnStateChanged += (_, _, _) => { };
        await _writer.AssignEntityProperties(nameof(AlarmTestEntity.ALARM_THRESHOLD), new Variant(value), token);
        await _alarm.ClearChangeMasksAsync(_entityServer.DefaultContext, true, token);
    }

}