using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Weapons;

internal static class FullSwing
{
    [ThreadStatic] private static bool t_isWeak;

    internal static void Begin(Player attacker) => t_isWeak = attacker.GetAttackStrengthScale(1.0f) < 1.0f;

    internal static void End() => t_isWeak = false;

    internal static bool IsFull(LivingEntity attacker) => !t_isWeak || attacker is not Player;
}
