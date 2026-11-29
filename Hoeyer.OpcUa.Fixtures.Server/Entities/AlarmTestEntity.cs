using Hoeyer.OpcUa.Core;
using Hoeyer.OpcUa.Core.Abstractions.Alarm;

namespace Hoeyer.OpcUa.Fixtures.Server.Entities;

[OpcUaEntity]
public class AlarmTestEntity
{
    public const int ALARM_THRESHOLD = 1; 
    [MaximumThresholdExceededAlarm(0, ALARM_THRESHOLD, "MyAlarm", AlarmSeverity.Critical)]
    public int Value { get; set; }
}