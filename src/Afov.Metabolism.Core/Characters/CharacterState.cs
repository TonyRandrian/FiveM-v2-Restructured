using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Characters;

public sealed class CharacterState
{
    public GaugeSet Gauges { get; }


    public CharacterState(GaugeSet gauges)
    {
        Gauges = Guard.NotNull(gauges, nameof(gauges));
    }
}
