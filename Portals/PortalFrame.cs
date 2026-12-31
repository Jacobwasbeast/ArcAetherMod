using System;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Portals;

internal static class PortalFrame
{
    internal const int Width = 2;
    internal const int Height = 3;

    private const int LowestPlatform = 70;
    private const int Margin = 10;

    internal static BlockPos Build(Level level, BlockPos wanted, DirectionAxis axis)
    {
        BlockPos corner = PortalGround.Find(level, wanted, axis) ?? BuildPlatform(level, wanted, axis);
        Place(level, corner, axis);
        return corner;
    }

    internal static void Place(Level level, BlockPos corner, DirectionAxis axis)
    {
        Direction along = PortalShape.AlongOf(axis);
        for (int i = -1; i <= Width; ++i)
        for (int y = -1; y <= Height; ++y)
        {
            BlockPos pos = corner.Relative(along, i).Above(y);
            if (i is < 0 or Width || y is < 0 or Height)
                level.SetBlockAndUpdate(pos, Blocks.Glowstone.DefaultBlockState);
            else
                level.RemoveBlock(pos);
        }

        new PortalShape(level, corner, axis).Fill();
    }

    private static BlockPos BuildPlatform(Level level, BlockPos wanted, DirectionAxis axis)
    {
        var corner = new BlockPos(wanted.X, Math.Clamp(wanted.Y, LowestPlatform, Level.MaxBuildHeight - Margin),
            wanted.Z);
        Direction along = PortalShape.AlongOf(axis);
        Direction across = along.GetClockWise();
        for (int depth = -1; depth <= 1; ++depth)
        for (int i = 0; i < Width; ++i)
        for (int y = -1; y < Height; ++y)
        {
            level.SetBlockAndUpdate(corner.Relative(along, i).Relative(across, depth).Above(y),
                (y < 0 ? Blocks.Glowstone : Blocks.Air).DefaultBlockState);
        }

        return corner;
    }
}
