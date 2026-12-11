using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Ports;

namespace Afov.Metabolism.Server.Persistence;

public sealed class InMemoryCharacterRepository : ICharacterRepository
{
    private readonly Dictionary<string, CharacterState> _saved = [with(StringComparer.Ordinal)];


    public CharacterState? Load(string characterId)
    {
        return _saved.TryGetValue(characterId, out CharacterState? state) ? state : null;
    }

    public void Save(string characterId, CharacterState state)
    {
        _saved[characterId] = state;
    }
}