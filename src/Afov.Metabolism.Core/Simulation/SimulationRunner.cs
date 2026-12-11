using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Simulation;

public sealed class SimulationRunner
{
    private readonly ActiveCharacters _characters;
    private readonly SimulationPipeline _pipeline;
    private readonly ILogger _logger;


    public SimulationRunner(ActiveCharacters characters, SimulationPipeline pipeline, ILogger logger)
    {
        _characters = Guard.NotNull(characters, nameof(characters));
        _pipeline = Guard.NotNull(pipeline, nameof(pipeline));
        _logger = Guard.NotNull(logger, nameof(logger));
    }

    public void Tick(TickContext context)
    {
        foreach (KeyValuePair<string, CharacterState> character in _characters.All)
        {
            try
            {
                _pipeline.Run(character.Value, context);
            }
            catch (Exception exception)
            {
                _logger.Error($"Simulation failed for character '{character.Key}'", exception);
            }
        }
    }
}
