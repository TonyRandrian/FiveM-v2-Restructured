using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Characters;

public sealed class CharacterFactory
{
    private readonly GaugeDefinition[] _gaugeDefinitions;


    public CharacterFactory(IEnumerable<GaugeDefinition> gaugeDefinitions)
    {
        _gaugeDefinitions = [.. Guard.NotNull(gaugeDefinitions, nameof(gaugeDefinitions))];
    }

    public CharacterState CreateNew()
    {
        return new CharacterState(GaugeSet.CreateNew(_gaugeDefinitions));
    }

}
