using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Dungeons.Layout;

internal static class DungeonChests
{
    private const int Tries = 5;
    private const int MimicTries = 2;

    internal static void Place(Level level, BlockPos pos, string loot, Random random)
    {
        bool isMimic = random.NextInt(Tries) < MimicTries;
        BlockState chest = GameBlocks.Chest.Reorient(level, pos, GameBlocks.Chest.DefaultBlockState);
        if (isMimic)
        {
            level.SetBlock(pos, AetherDungeons.ChestMimic.Face(chest.GetValue(ChestBlock.Facing)),
                Block.UpdateClients, false);
            return;
        }

        level.SetBlock(pos, chest, Block.UpdateClients, false);
        if (level.GetBlockEntity(pos) is ChestBlockEntity box)
            box.SetLootTable(new ResourceLocation(AetherMod.Id, loot), random.NextLong());
    }
}
