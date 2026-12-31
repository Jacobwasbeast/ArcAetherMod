using ArcAether.Mobs.Animals;
using ArcAether.Mobs.Moas;
using ArcAether.Terrain;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcAether.Feats;

internal static class FeatWatch
{
    private const int Interval = 10;

    internal static void Tick(ServerLevel level)
    {
        if (level.GetGameTime() % Interval != 0)
            return;
        bool isAether = AetherWorld.IsAether(level);
        foreach (Player player in level.Players)
        {
            FoundItems.Search(player);
            if (player.GetVehicle() is Phyg)
                AetherFeats.PhygRidden.Give(player);
            else if (player.GetVehicle() is Moa moa && moa.Breed == MoaBreeds.Black)
                AetherFeats.BlackMoaRidden.Give(player);
            if (!isAether)
                continue;
            if (AetherFeats.Entered.Give(player))
                StartingGifts.Give(player);
            if (player.IsSleeping())
                AetherFeats.Slept.Give(player);
        }
    }
}
