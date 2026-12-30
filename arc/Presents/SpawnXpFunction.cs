using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Conditions;
using ConsolesForever.Loot.Functions;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Presents;

internal sealed class SpawnXpFunction : LootItemFunction
{
    private const int LeastExperience = 6;
    private const int ExperienceSpread = 4;

    internal SpawnXpFunction(List<ILootItemCondition> conditions) : base(conditions)
    {
    }

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        if (context.BlockPosition is not { } pos)
            return item;
        int left = LeastExperience + random.NextInt(ExperienceSpread);
        while (left > 0)
        {
            int value = ExperienceOrb.GetExperienceValue(left);
            left -= value;
            context.Level.AddEntity(new ExperienceOrb(context.Level, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, value));
        }

        return item;
    }
}
