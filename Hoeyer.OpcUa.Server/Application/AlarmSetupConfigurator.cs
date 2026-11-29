using Hoeyer.OpcUa.Server.Abstractions.NodeManagement;
using Opc.Ua;

namespace Hoeyer.OpcUa.Server.Application;

internal sealed class AlarmSetupConfigurator<T> : INodeConfigurator<T>
{
    public void Configure(IManagedEntityNode managed, ISystemContext context)
    {
        managed.ChangeState(entityNode =>
        {
            var index = entityNode.BaseObject.NodeId.NamespaceIndex;
            foreach (var (property, alarmNode) in entityNode.AlarmsByProperty)
            {
                var nodeId = new NodeId(
                    $"{entityNode.BaseObject.BrowseName.Name}/Alarms/{property.BrowseName.Name}",
                    index
                );

                alarmNode.Create(context, nodeId, alarmNode.BrowseName, alarmNode.DisplayName, true);
                alarmNode.InputNode!.Value = property.NodeId;

                alarmNode.SetEnableState(context, true);

                alarmNode.Initialize(
                    context,
                    entityNode.BaseObject,
                    EventSeverity.Min,
                    new LocalizedText("Initialized"));

                property.OnWriteValue +=
                    (systemContext,
                        node,
                        range,
                        encoding,
                        ref value,
                        ref code,
                        ref timestamp
                    ) =>
                    {
                        double val = value.GetDouble();
                        if (val is not 0)
                        {
                            EvaluateAlarm(context, val, alarmNode);
                        }

                        return ServiceResult.Good;
                    };
            }
        });
    }

    private static void EvaluateAlarm(
        ISystemContext context,
        double value,
        LimitAlarmState alarm)
    {
        var active = value > alarm.HighLimit?.Value;

        var wasActive = alarm.ActiveState?.Id?.Value ?? false;

        if (active == wasActive)
            return;

        alarm.SetActiveState(
            context,
            active);

        alarm.ClearChangeMasks(context, true);
    }
}