using System;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Networking;

public sealed class PlayerConnectionEvents
{
    private readonly ActiveCharacters _characters;
    private readonly ILogger _logger;


    public PlayerConnectionEvents(ActiveCharacters characters, ILogger logger)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers["playerJoining"] += new Action<Player, string>(OnPlayerJoining);
        eventHandlers["playerDropped"] += new Action<Player, string>(OnPlayerDropped);
    }

    public void JoinAlreadyConnected(PlayerList players)
    {
        foreach (Player player in players)
            Join(player);
    }

    private void OnPlayerJoining([FromSource] Player player, string oldId)
    {
        Join(player);
    }

    private void OnPlayerDropped([FromSource] Player player, string reason)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        if (_characters.Leave(characterId))
            _logger.Info($"{player.Name} left ({reason}), character saved");
    }

    private void Join(Player player)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _characters.Join(characterId);
        _logger.Info($"{player.Name} joined as {characterId}");
    }
}
