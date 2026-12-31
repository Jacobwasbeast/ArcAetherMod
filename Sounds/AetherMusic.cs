using System;
using ArcAether.Rendering.Bosses;
using ArcAether.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Client.Audio;
using ConsolesForever.Client.Players;

namespace ArcAether.Sounds;

internal static class AetherMusic
{
    private const string Prefix = AetherMod.Id + ":music.";
    private const string World = Prefix + "aether";
    private const string Menu = "music.menu";
    private const string OtherWorld = "music.nether.";
    private const string Dragon = "music.dragon";
    private const string End = "music.end";

    internal static string Choose(string planned)
    {
        if (planned == Menu)
            return planned;
        if (FindBossTheme() is { } theme)
            return theme;
        return IsOvertaken(planned) || !IsAetherVisited() ? planned : World;
    }

    internal static bool Interrupts(string track) => track.StartsWith(Prefix, StringComparison.Ordinal);

    internal static void HurryBossTheme(SoundEngine engine)
    {
        if (engine.MusicState == MusicState.Idle && engine.MusicDelay > 0 && FindBossTheme() != null)
            engine.MusicDelay = 0;
    }

    private static bool IsOvertaken(string planned) =>
        planned is Dragon or End || planned.StartsWith(OtherWorld, StringComparison.Ordinal);

    private static bool IsAetherVisited()
    {
        foreach (MultiplayerLocalPlayer player in Minecraft.GetInstance().LocalPlayers)
        {
            if (player?.Level != null && AetherWorld.IsAether(player.Level))
                return true;
        }

        return false;
    }

    private static string FindBossTheme()
    {
        MultiplayerLocalPlayer[] players = Minecraft.GetInstance().LocalPlayers;
        for (int i = 0; i < players.Length; ++i)
        {
            if (players[i] != null && BossBars.FindTheme(i) is { } theme)
                return theme;
        }

        return null;
    }
}
