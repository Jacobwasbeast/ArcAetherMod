using System;
using ArcAether.Ground;
using ArcAether.Plants;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters;

internal static class FlowerWards
{
    private const int Reach = 10;
    private const int EnchantedReach = 40;
    private const int Rise = 5;

    internal static bool IsWarded(Level level, BlockPos pos)
    {
        for (int x = -EnchantedReach; x <= EnchantedReach; ++x)
        {
            for (int z = -EnchantedReach; z <= EnchantedReach; ++z)
            {
                int distance = x * x + z * z;
                if (distance > EnchantedReach * EnchantedReach || !level.HasChunkAt(pos.Offset(x, 0, z)))
                    continue;
                if (distance <= Reach * Reach ? HasFlower(level, pos.Offset(x, 0, z)) : IsEnchanted(level, pos, x, z))
                    return true;
            }
        }

        return false;
    }

    private static bool HasFlower(Level level, BlockPos pos)
    {
        for (int y = -Rise; y <= Rise; ++y)
        {
            if (IsFlower(level.GetBlock(pos.Above(y))))
                return true;
        }

        return false;
    }

    private static bool IsEnchanted(Level level, BlockPos pos, int x, int z)
    {
        int top = level.GetHeightmapHeight(pos.X + x, pos.Z + z);
        var flower = new BlockPos(pos.X + x, top, pos.Z + z);
        return Math.Abs(top - pos.Y) <= EnchantedReach && IsFlower(level.GetBlock(flower)) &&
               level.GetBlock(flower.Below()) == AetherGround.EnchantedGrass;
    }

    internal static bool IsFlower(Block block) =>
        block == AetherPlants.WhiteFlower || block == AetherPlants.PurpleFlower;
}
