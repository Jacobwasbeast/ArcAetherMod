using ArcAether.Dungeons.Layout;
using ArcAether.Dungeons.Templates;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Silver;

internal sealed class SilverChestPiece : TemplatePiece
{
    private const string Loot = "chests/dungeon/silver/silver_dungeon";

    internal SilverChestPiece(TemplateSpot spot, params BlockChange[] changes) : base(spot, changes) =>
        ChestLoot = Loot;

    private protected override void Furnish(Level level, string marker, BlockPos pos, Random random) =>
        base.Furnish(level, marker,
            new BlockPos(Box.X0 + random.NextInt(Box.GetXSpan()), pos.Y, Box.Z0 + random.NextInt(Box.GetZSpan())),
            random);
}
