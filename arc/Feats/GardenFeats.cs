using ArcAether.Ground;
using ArcAether.Mobs.Monsters;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Feats;

internal static class GardenFeats
{
    internal static void Note(Level level, Player player, BlockPos ground)
    {
        if (level.GetBlock(ground) == AetherGround.EnchantedGrass &&
            FlowerWards.IsFlower(level.GetBlock(ground.Above())))
            AetherFeats.PlantsWarded.Give(player);
    }
}
