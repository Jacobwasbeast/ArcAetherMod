using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Buckets;

internal sealed class SkyrootBucketDispensing : DefaultDispenseItemBehavior
{
    private readonly DefaultDispenseItemBehavior _toss = new();

    public override ItemInstance Execute(BlockSource source, ItemInstance item,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        BlockPos ahead = source.GetPos().Relative(source.GetBlockState().GetValue(DispenserBlock.Facing));
        if (!TakeWater(source.GetWorld(), ahead))
            return base.Execute(source, item, ref outcome);
        outcome = DefaultDispenseItemBehaviorOutcome.Success;
        var filled = new ItemInstance(SkyrootBuckets.GetTwin(Items.WaterBucket));
        item.Shrink(1);
        if (item.IsEmpty())
            return filled;
        if (((DispenserBlockEntity)source.GetEntity()).AddItem(filled) < 0)
            _toss.Dispense(source, filled);
        return item;
    }

    private static bool TakeWater(Level level, BlockPos pos)
    {
        if (IsSource(level.GetBlockState(pos)))
            level.RemoveBlock(pos);
        else if (IsSource(level.GetExtraBlockState(pos)))
            level.SetExtraBlock(pos, GameBlocks.Air.DefaultBlockState, (int)UpdateFlag.All, false);
        else
            return false;
        return true;
    }

    private static bool IsSource(BlockState state) =>
        state.GetMaterial() == Material.Water && state.GetBlock().IsLiquidBlock() &&
        state.GetValue(LiquidBlock.Level) == 0;
}
