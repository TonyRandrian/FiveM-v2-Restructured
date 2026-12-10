using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Simulation;

public class TickContext
{
    public float DeltaSeconds { get; }


    public TickContext(float deltaSeconds)
    {
        DeltaSeconds = Guard.NotNegative(deltaSeconds, nameof(deltaSeconds));
    }
}
