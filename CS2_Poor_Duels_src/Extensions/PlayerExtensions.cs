using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

namespace CS2_Poor_Duels.Extensions
{
    public partial class PluginExtensions
    {
        public void SetPlayerClanTag(CCSPlayerController player, string clanTag)
        {
            if (player == null || !player.IsValid || player.Connected != PlayerConnectedState.Connected || player.IsBot) return;

            player.Clan = clanTag;
            Utilities.SetStateChanged(player, "CCSPlayerController", "m_szClan");

            try
            {
                new EventNextlevelChanged(false).FireEventToClient(player);
            }
            catch (NativeException)
            {
                // Client may no longer be reachable on the network layer even though the
                // controller entity is still valid (e.g. mid-disconnect); safe to ignore.
            }
        }

    }
}