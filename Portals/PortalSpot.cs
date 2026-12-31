using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Portals;

internal readonly record struct PortalSpot(DirectionAxis Axis, double Along, double Up, double Across)
{
    private const double Middle = 0.5;
    private const float QuarterTurn = 90.0f;

    internal static PortalSpot Of(PortalShape shape, Entity entity)
    {
        bool isAlongX = shape.Axis == DirectionAxis.X;
        double along = isAlongX ? entity.X - shape.Corner.X : entity.Z - shape.Corner.Z;
        double across = isAlongX ? entity.Z - shape.Corner.Z : entity.X - shape.Corner.X;
        double spareWidth = shape.Width - entity.BbWidth;
        double spareHeight = shape.Height - entity.BbHeight;
        return new PortalSpot(shape.Axis,
            spareWidth > 0.0 ? Math.Clamp((along - entity.BbWidth / 2.0) / spareWidth, 0.0, 1.0) : Middle,
            spareHeight > 0.0 ? Math.Clamp((entity.Y - shape.Corner.Y) / spareHeight, 0.0, 1.0) : 0.0,
            across - Middle);
    }

    internal Vec3 PlaceIn(PortalShape shape, Entity entity)
    {
        double along = entity.BbWidth / 2.0 + (shape.Width - entity.BbWidth) * Along;
        double up = Math.Max(0.0, shape.Height - entity.BbHeight) * Up;
        double across = Middle + Across;
        bool isAlongX = shape.Axis == DirectionAxis.X;
        return Vec3.NewPermanent(shape.Corner.X + (isAlongX ? along : across), shape.Corner.Y + up,
            shape.Corner.Z + (isAlongX ? across : along));
    }

    internal float GetTurn(PortalShape shape) => shape.Axis == Axis ? 0.0f : QuarterTurn;
}
