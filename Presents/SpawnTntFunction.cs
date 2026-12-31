using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Conditions;
using ConsolesForever.Loot.Functions;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Presents;

internal sealed class SpawnTntFunction : LootItemFunction
{
    private const float SoundRange = 16.0f;

    internal SpawnTntFunction(List<ILootItemCondition> conditions) : base(conditions)
    {
    }

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        if (context.BlockPosition is not { } pos)
            return item;
        context.Level.AddEntity(new TntPresent(context.Level, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5));
        context.Level.PlaySound(null, pos, SoundEvents.TNTPrimed, SoundSource.Blocks, 1.0f, 1.0f,
            SoundRange);
        return item;
    }
}
