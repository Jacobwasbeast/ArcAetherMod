using Arc.Api.Loot;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Functions;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Whirlwinds;

internal sealed class WhirlwindSpawnFunction : LootItemFunction
{
    private const double Rise = 0.5;
    private const double Scatter = 0.125;
    private const float FullTurn = 360.0f;

    private readonly ResourceLocation _entity;
    private readonly int _count;

    private WhirlwindSpawnFunction(LootFunctionData data) : base(data.Conditions)
    {
        _entity = new ResourceLocation(JavaData.JsonString(data.Fields, "entity", string.Empty));
        _count = (int)JavaData.JsonNumber(data.Fields, "count", 1.0);
    }

    internal static void Register() =>
        LootFunctionRegistry.Register(AetherRegistry.Id("whirlwind_spawn_entity"),
            data => new WhirlwindSpawnFunction(data));

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        if (context.GetEntity(EntityTarget.This) is not { } source)
            return item;
        for (int i = 0; i < _count; ++i)
        {
            Entity entity = EntityIO.NewEntity(_entity, context.Level);
            entity.MoveTo(source.X, source.Y + Rise, source.Z, random.NextFloat() * FullTurn, 0.0f);
            entity.Xd = (random.NextDouble() - random.NextDouble()) * Scatter;
            entity.Zd = (random.NextDouble() - random.NextDouble()) * Scatter;
            context.Level.AddEntity(entity);
        }

        return item;
    }
}
