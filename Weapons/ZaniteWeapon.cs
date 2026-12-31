using System;
using ArcAether.Gear;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class ZaniteWeapon : WeaponAbility
{
    internal override double ChangeDamage(ItemInstance weapon, double damage) =>
        damage + Math.Max(0.0, Math.Round(ZaniteWear.Strengthen(weapon, (float)damage) - damage));
}
