using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Structures.Templates;
using ConsolesForever.Levels;
using System.Collections.Generic;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Dungeons.Templates;

internal sealed class TemplateSpot
{
    private readonly DungeonTemplate _template;
    private readonly JavaPlacement _placement;

    internal TemplateSpot(string template, BlockPos corner, Rotation rotation, BlockPos pivot = default)
    {
        _template = DungeonTemplates.Get(template);
        _placement = new JavaPlacement(rotation) { RotationPivot = pivot };
        Corner = corner;
        Box = _template.GetBox(corner, _placement);
    }

    internal BlockPos Corner { get; }

    internal BoundingBox Box { get; }

    internal Rotation Rotation => _placement.Rotation;

    internal static TemplateSpot TurnInPlace(string template, BlockPos corner, Rotation rotation)
    {
        BlockPos size = DungeonTemplates.Get(template).Size;
        return new TemplateSpot(template, corner, rotation, new BlockPos(size.X / 2, 0, size.Z / 2));
    }

    internal BlockPos Find(BlockPos pos)
    {
        BlockPos pivot = _placement.RotationPivot;
        return StructureTemplate.Transform(pos.Subtract(pivot), Mirror.None, Rotation).Offset(pivot).Offset(Corner);
    }

    internal Vec3 Find(Vec3 spot)
    {
        BlockPos pivot = _placement.RotationPivot;
        double x = spot.X;
        double z = spot.Z;
        if (Rotation == Rotation.Clockwise90)
            (x, z) = (pivot.X + pivot.Z + 1.0 - spot.Z, pivot.Z - pivot.X + spot.X);
        else if (Rotation == Rotation.Clockwise180)
            (x, z) = (2.0 * pivot.X + 1.0 - spot.X, 2.0 * pivot.Z + 1.0 - spot.Z);
        else if (Rotation == Rotation.Counterclockwise90)
            (x, z) = (pivot.X - pivot.Z + spot.Z, pivot.X + pivot.Z + 1.0 - spot.X);
        return new Vec3(Corner.X + x, Corner.Y + spot.Y, Corner.Z + z);
    }

    internal void Place(Level level, BoundingBox clip, BlockChange[] changes)
    {
        foreach (TemplateBlock block in _template.Blocks)
        {
            BlockPos pos = Find(block.Pos);
            if (!clip.IsInside(pos) || Change(level, pos, block.State, changes) is not { } state)
                continue;
            level.SetBlock(pos, state.GetBlock().Rotate(state, Rotation), Block.UpdateClients, false);
            if (block.IsFlooded)
                level.SetExtraBlock(pos, GameBlocks.Water.DefaultBlockState, Block.UpdateClients, false);
        }
    }

    internal IEnumerable<TemplateMarker> FindMarkers(BoundingBox clip)
    {
        foreach (TemplateMarker marker in _template.Markers)
        {
            BlockPos pos = Find(marker.Pos);
            if (clip.IsInside(pos))
                yield return marker with { Pos = pos };
        }
    }

    private BlockState Change(Level level, BlockPos pos, BlockState state, BlockChange[] changes)
    {
        foreach (BlockChange change in changes)
        {
            state = change.Change(level, this, pos, state);
            if (state == null)
                return null;
        }

        return state;
    }
}
