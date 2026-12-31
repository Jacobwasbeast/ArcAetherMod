using ArcAether.Dungeons.Templates;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Layout;

internal class TemplatePiece : DungeonPiece
{
    private const string ChestMarker = "Chest";

    private readonly BlockChange[] _changes;

    internal TemplatePiece(TemplateSpot spot, params BlockChange[] changes) : base(spot.Box)
    {
        Spot = spot;
        _changes = changes;
    }

    internal TemplateSpot Spot { get; }

    internal Rotation Rotation => Spot.Rotation;

    internal Direction Facing => Rotation.Rotate(Direction.South);

    internal string ChestLoot { get; init; }

    internal override void Build(Level level, BoundingBox clip, Random random)
    {
        Spot.Place(level, clip, _changes);
        foreach (TemplateMarker marker in Spot.FindMarkers(clip))
        {
            level.RemoveBlock(marker.Pos);
            Furnish(level, marker.Name, marker.Pos, random);
        }
    }

    private protected virtual void Furnish(Level level, string marker, BlockPos pos, Random random)
    {
        if (marker == ChestMarker)
            DungeonChests.Place(level, pos, ChestLoot, random);
    }
}
