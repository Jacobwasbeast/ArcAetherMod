using System.Collections.Generic;
using Arc.Api.Loot;
using ConsolesForever.Items;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Conditions;
using ConsolesForever.Loot.Functions;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons;

internal sealed class TreasureLockFunction : LootItemFunction
{
    private TreasureLockFunction(List<ILootItemCondition> conditions) : base(conditions)
    {
    }

    internal static void Register() => LootFunctionRegistry.Register(AetherRegistry.Id("copy_treasure_lock"),
        data => new TreasureLockFunction(data.Conditions));

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        if (context.BlockEntity is TreasureChestBlockEntity chest)
            item.AddTagElement(BlockItem.BlockEntityTag, chest.ToClientTag(new CompoundTag()));
        return item;
    }
}
