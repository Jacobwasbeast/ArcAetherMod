using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Ground;

public sealed class AetherFarmBlock : FarmBlock
{
    internal AetherFarmBlock() => MaterialColor = MaterialColor.TerracottaCyan;

    public override Item GetResource(BlockState state, Random random, int lootBonus) =>
        Item.ByBlock(AetherGround.Dirt);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) =>
        new(AetherGround.Dirt);

    internal static bool AnswerAsFarmland(BlockState state, ref Block result)
    {
        if (state.GetBlock() is not AetherFarmBlock)
            return true;
        result = ConsolesForever.Blocks.Blocks.Farmland;
        return false;
    }
}
