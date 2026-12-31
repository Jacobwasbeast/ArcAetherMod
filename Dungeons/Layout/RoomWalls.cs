using System;
using ConsolesForever.Core;

namespace ArcAether.Dungeons.Layout;

internal static class RoomWalls
{
    internal static BlockPos FindOpening(BoundingBox room, Direction direction, int width)
    {
        int fromCenter = (direction.Axis == DirectionAxis.X ? room.GetZSpan() : room.GetXSpan()) + 1 >> 1;
        int aside = width >> 1;
        int x = direction.StepX * fromCenter - direction.StepZ * aside - Math.Max(0, direction.StepX) +
                Math.Min(0, direction.StepZ);
        int z = direction.StepZ * fromCenter + direction.StepX * aside - Math.Max(0, direction.StepZ) -
                Math.Max(0, direction.StepX);
        return new BlockPos(room.X0 + room.GetXSpan() / 2 + x, room.Y0, room.Z0 + room.GetZSpan() / 2 + z);
    }
}
