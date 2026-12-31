using System;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Bosses;

internal static class SliderPath
{
    private static readonly Tag<Block> s_unbreakable = TagRegistry.Block(AetherRegistry.Id("slider_unbreakable"));

    internal static bool IsUnbreakable(BlockState state) => s_unbreakable.Contains(state.GetBlock());

    internal static Direction FindDirection(double x, double y, double z)
    {
        double absX = Math.Abs(x);
        double absY = Math.Abs(y);
        double absZ = Math.Abs(z);
        if (absY > absX && absY > absZ)
            return y > 0.0 ? Direction.UP : Direction.Down;
        if (absX > absZ)
            return x > 0.0 ? Direction.East : Direction.West;
        return z > 0.0 ? Direction.South : Direction.North;
    }

    internal static AABB FindSpaceBeside(AABB box, Direction direction)
    {
        if (direction == Direction.UP)
            return new AABB(box.MinX, box.MaxY, box.MinZ, box.MaxX, box.MaxY + 1.0, box.MaxZ);
        if (direction == Direction.Down)
            return new AABB(box.MinX, box.MinY - 1.0, box.MinZ, box.MaxX, box.MinY, box.MaxZ);
        if (direction == Direction.North)
            return new AABB(box.MinX, box.MinY, box.MinZ - 1.0, box.MaxX, box.MaxY, box.MinZ);
        if (direction == Direction.South)
            return new AABB(box.MinX, box.MinY, box.MaxZ, box.MaxX, box.MaxY, box.MaxZ + 1.0);
        return direction == Direction.East
            ? new AABB(box.MaxX, box.MinY, box.MinZ, box.MaxX + 1.0, box.MaxY, box.MaxZ)
            : new AABB(box.MinX - 1.0, box.MinY, box.MinZ, box.MinX, box.MaxY, box.MaxZ);
    }

    internal static bool IsLayerBlocked(Level level, AABB box, int y)
    {
        for (int x = Mth.Floor(box.MinX); x < box.MaxX; x++)
        for (int z = Mth.Floor(box.MinZ); z < box.MaxZ; z++)
        {
            var pos = new BlockPos(x, y, z);
            if (IsUnbreakable(level.GetBlockState(pos)))
                return true;
        }

        return false;
    }
}
