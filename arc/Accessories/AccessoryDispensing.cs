using System.Collections.Generic;
using ArcCurios;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Selectors;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories;

internal sealed class AccessoryDispensing : DefaultDispenseItemBehavior
{
    public override ItemInstance Execute(BlockSource source, ItemInstance dispensed,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        BlockPos pos = source.GetPos().Relative(source.GetBlockState().GetValue(DispenserBlock.Facing));
        AABB area = AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1, pos.Y + 1, pos.Z + 1);
        List<Entity> players = source.GetWorld().GetEntitiesOfClass(typeof(Player), area,
            EntitySelector.NoSpectators, false);
        foreach (Entity entity in players)
        {
            if (!Curios.Of((Player)entity).TryEquip(dispensed))
                continue;
            outcome = DefaultDispenseItemBehaviorOutcome.Success;
            return dispensed;
        }

        return base.Execute(source, dispensed, ref outcome);
    }
}
