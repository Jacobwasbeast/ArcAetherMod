using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcAether.Materials;

internal sealed class GroundChangeDispensing : OptionalDispenseItemBehavior
{
    public override ItemInstance Execute(BlockSource source, ItemInstance item,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        BlockPos target = source.GetPos().Relative(source.GetBlockState().GetValue(DispenserBlock.Facing));
        bool changed = ((GroundChangingItem)item.GetItem()).Change(source.GetWorld(), target);
        if (changed)
            item.Shrink(1);
        outcome = changed ? DefaultDispenseItemBehaviorOutcome.Success : DefaultDispenseItemBehaviorOutcome.Failure;
        return item;
    }
}
