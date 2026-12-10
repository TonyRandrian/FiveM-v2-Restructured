using Afov.Metabolism.Core.Characters;

namespace Afov.Metabolism.Core.Simulation;

public interface ISimulationSystem
{
    SimulationPhase Phase { get; }


    void Update(CharacterState state, TickContext context);
}
