using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcAether.Ground;

internal static class SlickGround
{
    internal const float Friction = 1.1f;

    private const double TopSpeed = 1.0;

    internal static float FastFriction => 0.99f;

    internal static bool IsTooFast(Entity entity) =>
        Math.Abs(entity.Xd) > TopSpeed || Math.Abs(entity.Zd) > TopSpeed;

    internal static bool IsUnder(Entity entity)
    {
        var below = new BlockPos(Mth.Floor(entity.X), Mth.Floor(entity.BoundingBox.MinY - 1.0),
            Mth.Floor(entity.Z));
        return entity.OnGround && entity.Level.GetBlock(below) is ISlickBlock;
    }

    internal static void Cap(Entity entity)
    {
        if (!IsTooFast(entity) || !IsUnder(entity))
            return;
        entity.Xd = Math.Clamp(entity.Xd, -TopSpeed, TopSpeed);
        entity.Zd = Math.Clamp(entity.Zd, -TopSpeed, TopSpeed);
    }
}
