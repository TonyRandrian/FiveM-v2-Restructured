using Afov.Metabolism.Core.Characters;

namespace Afov.Metabolism.Core.Ports;

public interface ICharacterRepository
{
    CharacterState? Load(string characterId);
    void Save(string characterId, CharacterState state);
}
