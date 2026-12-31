using Arc.Api.Entity;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using System;

namespace ArcAether.LifeShards;

internal static class ExtraHealth
{
    internal const int MostShards = 10;

    internal const int HealthPerShard = 2;

    private static readonly ModifierId s_shards = AttributeModifierIds.Get(AetherRegistry.Id("life_shard_health"));

    internal static int CountShards(Player player) =>
        player.GetAttribute(SharedMonsterAttributes.MaxHealth).GetModifier(s_shards) is { } modifier
            ? (int)Math.Round(modifier.Amount) / HealthPerShard
            : 0;

    internal static void SetShards(Player player, int count)
    {
        AttributeInstance health = player.GetAttribute(SharedMonsterAttributes.MaxHealth);
        health.RemoveModifier(s_shards);
        health.AddModifier(new AttributeModifier(s_shards, count * HealthPerShard, 0));
    }

    internal static void Keep(ServerPlayer oldPlayer, ServerPlayer newPlayer, bool alive)
    {
        int count = CountShards(oldPlayer);
        if (count > 0)
            SetShards(newPlayer, count);
    }

    internal static void Refill(ServerPlayer oldPlayer, ServerPlayer newPlayer, bool alive)
    {
        if (!alive && CountShards(newPlayer) > 0)
            newPlayer.SetHealth(newPlayer.GetMaxHealth());
    }
}
