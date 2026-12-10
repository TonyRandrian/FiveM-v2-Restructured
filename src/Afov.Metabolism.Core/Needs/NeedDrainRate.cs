using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Needs;

public sealed class NeedDrainRate
{
    public string GaugeId { get; }
    public float DrainPerSecond { get; }


    public NeedDrainRate(string gaugeId, float drainPerSecond)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        DrainPerSecond = Guard.NotNegative(drainPerSecond, nameof(drainPerSecond));
    }
}
