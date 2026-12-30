using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Portals;

internal sealed class PortalShape
{
    private const int LeastWidth = 2;
    private const int LeastHeight = 3;
    private const int Longest = 21;

    private static readonly Tag<Block> s_frame = TagRegistry.Block(AetherRegistry.Id("aether_portal_blocks"));

    private readonly Level _level;
    private readonly Direction _along;
    private int _portals;

    internal PortalShape(Level level, BlockPos pos, DirectionAxis axis)
    {
        _level = level;
        Axis = axis;
        _along = AlongOf(axis);
        int lowest = pos.Y - Longest;
        while (pos.Y > 0 && pos.Y > lowest && IsOpen(pos.Below()))
            pos = pos.Below();
        int back = CountToFrame(pos, _along.GetOpposite());
        if (back == 0)
            return;
        Corner = pos.Relative(_along, 1 - back);
        Width = CountToFrame(Corner, _along);
        if (Width >= LeastWidth)
            Height = CountRows();
    }

    internal DirectionAxis Axis { get; }

    internal BlockPos Corner { get; }

    internal int Width { get; }

    internal int Height { get; }

    internal bool IsComplete => IsValid && _portals == Width * Height;

    private bool IsValid => Width is >= LeastWidth and <= Longest && Height is >= LeastHeight and <= Longest;

    internal static Direction AlongOf(DirectionAxis axis) =>
        axis == DirectionAxis.X ? Direction.East : Direction.South;

    internal static PortalShape FindEmpty(Level level, BlockPos pos)
    {
        var shape = new PortalShape(level, pos, DirectionAxis.X);
        if (shape.IsEmpty)
            return shape;
        shape = new PortalShape(level, pos, DirectionAxis.Z);
        return shape.IsEmpty ? shape : null;
    }

    internal void Fill()
    {
        BlockState portal = AetherPortals.Portal.DefaultBlockState.SetValue(PortalBlock.Axis, Axis);
        for (int i = 0; i < Width * Height; ++i)
            _level.SetBlock(Corner.Relative(_along, i % Width).Above(i / Width), portal, Block.UpdateClients, false);
    }

    private bool IsEmpty => IsValid && _portals == 0;

    private int CountToFrame(BlockPos start, Direction direction)
    {
        for (int i = 0; i <= Longest; ++i)
        {
            BlockPos pos = start.Relative(direction, i);
            if (IsFrame(pos))
                return i;
            if (!IsOpen(pos) || !IsFrame(pos.Below()))
                return 0;
        }

        return 0;
    }

    private int CountRows()
    {
        for (int row = 0; row <= Longest; ++row)
        {
            BlockPos start = Corner.Above(row);
            if (IsFrame(start))
                return HasLintel(start) ? row : 0;
            if (!IsFrame(start.Relative(_along, -1)) || !IsFrame(start.Relative(_along, Width)))
                return 0;
            for (int i = 0; i < Width; ++i)
            {
                BlockPos pos = start.Relative(_along, i);
                if (!IsOpen(pos))
                    return 0;
                if (_level.GetBlock(pos) == AetherPortals.Portal)
                    ++_portals;
            }
        }

        return 0;
    }

    private bool HasLintel(BlockPos start)
    {
        for (int i = 1; i < Width; ++i)
        {
            if (!IsFrame(start.Relative(_along, i)))
                return false;
        }

        return true;
    }

    private bool IsFrame(BlockPos pos) => s_frame.Contains(_level.GetBlock(pos));

    private bool IsOpen(BlockPos pos)
    {
        BlockState state = _level.GetBlockState(pos);
        Material material = state.GetMaterial();
        return material == Material.Air || state.GetBlock() is LiquidBlock && material == Material.Water ||
               state.GetBlock() == AetherPortals.Portal;
    }
}
