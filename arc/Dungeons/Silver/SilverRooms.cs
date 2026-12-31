using ArcAether.Building;
using ArcAether.Dungeons.Layout;
using ArcAether.Dungeons.Templates;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Core;

namespace ArcAether.Dungeons.Silver;

internal static class SilverRooms
{
    private const string Folder = "silver_dungeon/";
    private const string ChestRoom = Folder + "chest_room";
    private const int TurnInset = 4;

    private static readonly Vec3 s_bossSpot = new(11.0, 6.0, 3.0);

    private static readonly BlockSwap s_glow =
        new(DungeonStones.Angelic.Locked, DungeonStones.LightAngelic.Locked, 0.05f);

    private static readonly RandomSwaps s_worn = new(SwapArea.Everywhere, s_glow,
        new BlockSwap(AetherMasonry.Holystone, AetherMasonry.MossyHolystone, 0.034f));

    private static readonly RandomSwaps s_trapped = new(SwapArea.Everywhere,
        new BlockSwap(DungeonStones.Angelic.Locked, AetherDungeons.TrappedAngelicStone, 0.117f),
        new BlockSwap(DungeonStones.Angelic.Locked, AetherDungeons.TrappedLightAngelicStone, 0.0034f));

    private static readonly RandomSwaps s_glowingWalls = new(SwapArea.Walls, s_glow);

    internal static int RearLength => DungeonTemplates.Get(Folder + "rear").Size.Z;

    internal static TemplatePiece MakeTemple(string name, BlockPos pos, Rotation rotation) =>
        new(new TemplateSpot(Folder + name, pos, rotation), s_worn, DoubledDrops.Rule);

    internal static TemplatePiece MakeFloor(BlockPos pos, Rotation rotation) =>
        new(new TemplateSpot(Folder + "floor", pos, rotation), s_worn, s_trapped, DoubledDrops.Rule);

    internal static TemplatePiece MakeStairs(string name, BlockPos pos, Rotation rotation) =>
        new(Center(Folder + name, pos, rotation), s_worn, DoubledDrops.Rule);

    internal static TemplatePiece MakeChestRoom(BlockPos pos, Rotation rotation) =>
        new SilverChestPiece(Center(ChestRoom, pos, rotation), s_worn, DoubledDrops.Rule);

    internal static BossRoomPiece MakeBossRoom(BlockPos pos, Rotation rotation) =>
        new(new TemplateSpot(Folder + "boss_room", pos, rotation), DungeonKind.Silver, DungeonBosses.ValkyrieQueen,
            s_bossSpot, s_glowingWalls, DoubledDrops.Rule);

    private static TemplateSpot Center(string template, BlockPos pos, Rotation rotation)
    {
        BlockPos size = DungeonTemplates.Get(template).Size;
        return new TemplateSpot(template, pos, rotation,
            new BlockPos(size.X / 2 - TurnInset, 0, size.Z / 2 - TurnInset));
    }
}
