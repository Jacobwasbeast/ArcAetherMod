using System;
using ArcAether.Armour;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcAether.Accessories.Abilities;

internal sealed class FeatherAbility : AccessoryAbility
{
    private const double FallingSpeed = -0.06;
    private const double Slowing = 0.6;
    private const float SafeFall = 1.0f;

    internal override void Tick(Player wearer, ItemInstance stack)
    {
        if (wearer is ServerPlayer { Connection: not null } faller)
            faller.Connection.AboveGroundTickCount = 0;
        if (wearer.OnGround || wearer.IsFallFlying() || wearer.IsInWater() || wearer.IsInLava() ||
            wearer.IsSneaking() || wearer.Abilities.Flying)
            return;
        wearer.FallDistance = Math.Min(wearer.FallDistance, SafeFall);
        if (WornArmour.Steers(wearer) && wearer.Yd <= FallingSpeed)
            wearer.Yd *= Slowing;
    }
}
