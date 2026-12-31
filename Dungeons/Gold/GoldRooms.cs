using ArcAether.Building;
using ArcAether.Dungeons.Layout;
using ArcAether.Dungeons.Templates;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Core;

namespace ArcAether.Dungeons.Gold;

internal static class GoldRooms
{
    private const string Folder = "gold_dungeon/";
    private const string BossRoom = Folder + "boss_room";
    private const string Tunnel = Folder + "tunnel";
    private const int TunnelGap = 3;

    private static readonly Vec3 s_bossSpot = new(11.5, 2.5, 16.5);

    private static readonly RandomSwaps s_glowing = new(SwapArea.Everywhere,
        new BlockSwap(DungeonStones.Hellfire.Locked, DungeonStones.LightHellfire.Locked, 0.1f));

    private static readonly RandomSwaps s_mossy = new(SwapArea.Everywhere,
        new BlockSwap(AetherMasonry.Holystone, AetherMasonry.MossyHolystone, 0.2f));

    internal static int TunnelWidth => DungeonTemplates.Get(Tunnel).Size.X;

    internal static TemplatePiece MakeLand(string name, BlockPos pos) =>
        new(new TemplateSpot(Folder + name, pos, Rotation.None), SoilSeep.Rule, DoubledDrops.Rule);

    internal static TemplatePiece MakeStub(BlockPos center) =>
        MakeLand("stub", center.Subtract(FindMiddle(Folder + "stub")));

    internal static BossRoomPiece MakeBossRoom(BlockPos center, Rotation rotation)
    {
        BlockPos corner = center.Subtract(FindMiddle(BossRoom)).Relative(rotation.Rotate(Direction.North));
        return new BossRoomPiece(TemplateSpot.TurnInPlace(BossRoom, corner, rotation), DungeonKind.Gold,
            DungeonBosses.SunSpirit, s_bossSpot, s_glowing);
    }

    internal static TemplatePiece MakeTunnel(BoundingBox bossRoom, Rotation rotation)
    {
        Direction ahead = rotation.Rotate(Direction.South);
        BlockPos pos = RoomWalls.FindOpening(bossRoom, ahead, TunnelWidth).Relative(ahead, TunnelGap).Above();
        return new TemplatePiece(new TemplateSpot(Tunnel, pos, rotation), s_mossy, OpenAirKept.Rule,
            DoubledDrops.Rule);
    }

    private static BlockPos FindMiddle(string template)
    {
        BlockPos size = DungeonTemplates.Get(template).Size;
        return new BlockPos(size.X / 2, size.Y / 2, size.Z / 2);
    }
}
