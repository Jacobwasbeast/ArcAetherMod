using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Mobs.Monsters.Whirlwinds;

internal static class WhirlwindPull
{
    private const double Reach = 2.5;
    private const float RidingShare = 0.6f;
    private const double Grip = 1.5;
    private const double Lift = 0.125;
    private const double HighDrop = -0.45;
    private const double HighLift = 0.35;
    private const double HighSwing = 1.5;
    private const double Swing = 0.1;
    private const double SwingRadius = 0.25;
    private const double SwingLead = 160.0 * Math.PI / 180.0;
    private const double Tug = 0.01;

    internal static bool Drag(Whirlwind whirlwind)
    {
        AABB reach = whirlwind.BoundingBox.Grow(Reach, Reach, Reach);
        bool isCrowded = false;
        foreach (Entity entity in whirlwind.Level.GetEntities(whirlwind, reach, null))
        {
            if (entity.Removed || MobTag.IgnoresWhirlwinds.Contains(entity))
                continue;
            isCrowded = true;
            Drag(whirlwind, entity);
        }

        return isCrowded;
    }

    private static void Drag(Whirlwind whirlwind, Entity entity)
    {
        double height = entity.Y - entity.GetRidingHeight() * RidingShare - whirlwind.Y;
        double distance = whirlwind.DistanceTo(entity);
        double angle = Math.Atan2(whirlwind.X - entity.X, whirlwind.Z - entity.Z);
        if (distance > Grip + height)
        {
            entity.Xd += Math.Sin(angle) * Tug;
            entity.Zd += Math.Cos(angle) * Tug;
            return;
        }

        entity.FallDistance = 0.0f;
        entity.Yd = Lift;
        if (height > Grip)
        {
            entity.Yd = HighDrop + height * HighLift;
            distance += height * HighSwing;
        }

        angle += SwingLead;
        entity.Xd = -Math.Cos(angle) * (distance + SwingRadius) * Swing;
        entity.Zd = Math.Sin(angle) * (distance + SwingRadius) * Swing;
    }
}
