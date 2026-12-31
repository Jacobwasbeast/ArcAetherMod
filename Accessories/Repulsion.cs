using System;
using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using Arc.Api.Tags;
using ArcAether.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Accessories;

internal static class Repulsion
{
    internal const int FlashTicks = 150;

    private const double Rebound = -0.125;
    private const float TurnAround = 170.0f;
    private const float TurnSpread = 20.0f;

    private static AttachmentType<Stance> s_stance;

    internal static void Register()
    {
        s_stance = AttachmentRegistry.Create<Stance>(AetherRegistry.Id("repulsion_stance")).Register();
        ProjectileEvents.AllowHit.Register(static (projectile, shooter, hit) => !Repels(projectile, shooter, hit));
    }

    internal static void Watch(Player wearer)
    {
        if (!wearer.Attachments().Has(s_stance))
            wearer.Attachments().Set(s_stance, new Stance());
        wearer.Attachments().Get(s_stance).Follow(wearer);
    }

    internal static bool IsReady(Player wearer) =>
        wearer.Attachments().Has(s_stance) && wearer.Attachments().Get(s_stance).IsStill;

    internal static float GetFlash(Player wearer) => wearer.Attachments().Has(s_stance)
        ? wearer.Attachments().Get(s_stance).GetFlash(wearer.TickCount)
        : 0.0f;

    private static bool Repels(Entity projectile, Entity shooter, HitResult hit)
    {
        if (hit.Type != HitResultType.Entity || hit.Entity is not Player wearer || !IsReady(wearer) ||
            !MobTag.Deflectable.Contains(projectile))
            return false;
        ItemInstance shield = WornAccessories.Find(wearer, AetherAccessories.ShieldOfRepulsion);
        if (shield.IsEmpty())
            return false;
        if (wearer.Level.IsClientSide)
            wearer.Attachments().Get(s_stance).Flash(wearer.TickCount);
        if (shooter == wearer)
            return true;
        TurnBack(projectile);
        if (!wearer.Level.IsClientSide)
            shield.HurtAndBreak(1, wearer);
        return true;
    }

    private static void TurnBack(Entity projectile)
    {
        projectile.Xd *= Rebound;
        projectile.Yd *= Rebound;
        projectile.Zd *= Rebound;
        projectile.YRot += TurnAround + projectile.Level.Random.NextFloat() * TurnSpread;
        projectile.HurtMarked = true;
        if (projectile is not Fireball fireball)
            return;
        fireball.PowerX = -fireball.PowerX;
        fireball.PowerY = -fireball.PowerY;
        fireball.PowerZ = -fireball.PowerZ;
    }

    private sealed class Stance
    {
        private double _x;
        private double _y;
        private double _z;
        private int _flashStart = -FlashTicks;

        internal bool IsStill { get; private set; }

        internal void Follow(Player wearer)
        {
            IsStill = wearer.X == _x && wearer.Y == _y && wearer.Z == _z;
            _x = wearer.X;
            _y = wearer.Y;
            _z = wearer.Z;
        }

        internal void Flash(int tick) => _flashStart = tick;

        internal float GetFlash(int tick) => Math.Max(0.0f, 1.0f - (float)(tick - _flashStart) / FlashTicks);
    }
}
