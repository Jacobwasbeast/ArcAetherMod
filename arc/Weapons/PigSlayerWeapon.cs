using System;
using Arc.Api.Tags;
using ArcAether.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class PigSlayerWeapon : WeaponAbility
{
    private const float ExtraDamage = 16.0f;
    private const int RepeatChance = 4;
    private const int FlameCount = 20;
    private const double FlameSpeed = 0.02;

    private static readonly Tag<Item> s_drops = TagRegistry.Item(AetherRegistry.Id("pig_drops"));

    internal override float GetExtraDamage(ItemInstance weapon, LivingEntity target) =>
        MobTag.Pigs.Contains(target) ? ExtraDamage : 0.0f;

    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker)
    {
        if (!MobTag.Pigs.Contains(target))
            return;
        if (target is PigZombie piglin && attacker is not Player { Abilities.Instabuild: true })
        {
            piglin.SetTarget(attacker);
            piglin.AlertOthers();
        }

        target.Level.SendParticles(ParticleType.ParticleFlame, target.X, target.Y + target.BbHeight / 2.0f, target.Z,
            FlameCount, target.BbWidth / 2.0f, target.BbHeight / 4.0f, target.BbWidth / 2.0f, FlameSpeed,
            Array.Empty<int>());
    }

    internal override bool RepeatsDrops(LivingEntity target) =>
        MobTag.Pigs.Contains(target) && target.Random.NextInt(RepeatChance) == 0;

    internal override bool Repeats(ItemInstance drop) => s_drops.Contains(drop.GetItem());
}
