using CitizenFX.Core;

namespace Afov.Metabolism.Server.Networking;

internal static class PlayerIdentity
{
    public static string CharacterIdOf(Player player)
    {
        string? license = player.Identifiers["license"];

        return string.IsNullOrEmpty(license)
            ? $"session:{player.Handle}"
            : $"license:{license}";
    }
}
