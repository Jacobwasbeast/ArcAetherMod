using ArcAether.Building;
using ArcAether.Dungeons.Layout;
using ArcAether.Dungeons.Templates;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Core;

namespace ArcAether.Dungeons.Bronze;

internal static class BronzeRooms
{
    private const string Folder = "bronze_dungeon/";
    private const string BossRoom = Folder + "boss_room";
    private const string Room = Folder + "chest_room";
    private const string Hallway = Folder + "square_tunnel";
    private const string Loot = "chests/dungeon/bronze/bronze_dungeon";

    private static readonly Vec3 s_bossSpot = new(8.0, 4.0, 8.0);

    private static readonly ExistingBlocksKept s_kept = new("non_tunnel_replaceable");

    private static readonly RandomSwaps s_glowing = new(SwapArea.Everywhere,
        new BlockSwap(AetherMasonry.CarvedStone, AetherMasonry.SentryStone, 0.1f),
        new BlockSwap(AetherMasonry.Holystone, AetherMasonry.MossyHolystone, 0.2f));

    private static readonly RandomSwaps s_trapped = new(SwapArea.Floor,
        new BlockSwap(AetherMasonry.CarvedStone, AetherDungeons.TrappedCarvedStone, 0.13f),
        new BlockSwap(AetherMasonry.SentryStone, AetherDungeons.TrappedSentryStone, 0.003f));

    private static readonly RandomSwaps s_lockedGlowing = new(SwapArea.Everywhere,
        new BlockSwap(DungeonStones.Carved.Locked, DungeonStones.Sentry.Locked, 0.05f));

    internal static int BossRoomHeight => DungeonTemplates.Get(BossRoom).Size.Y;

    internal static BlockPos BossRoomSize => DungeonTemplates.Get(BossRoom).Size;

    internal static BlockPos RoomSize => DungeonTemplates.Get(Room).Size;

    internal static BlockPos HallwaySize => DungeonTemplates.Get(Hallway).Size;

    internal static BlockPos EntranceSize => DungeonTemplates.Get(Folder + "entrance").Size;

    internal static TemplatePiece MakeRoom(BlockPos pos, Rotation rotation) => Make(Room, pos, rotation);

    internal static TemplatePiece MakeLobby(BlockPos pos, Rotation rotation) => Make(Folder + "lobby", pos, rotation);

    internal static TemplatePiece MakeHallway(BlockPos pos, Rotation rotation) => Make(Hallway, pos, rotation);

    internal static TemplatePiece MakeEntrance(BlockPos pos, Rotation rotation) =>
        Make(Folder + "entrance", pos, rotation);

    internal static TemplatePiece MakeTunnel(BlockPos pos, Rotation rotation) =>
        new(new TemplateSpot(Folder + "end_corridor", pos, rotation), s_kept, s_glowing, DoubledDrops.Rule);

    internal static BossRoomPiece MakeBossRoom(BlockPos pos, Rotation rotation) =>
        new(TemplateSpot.TurnInPlace(BossRoom, pos, rotation), DungeonKind.Bronze, DungeonBosses.Slider, s_bossSpot,
            s_lockedGlowing);

    internal static BoundingBox FindRoomBox(BlockPos pos, Rotation rotation) =>
        new TemplateSpot(Room, pos, rotation).Box;

    private static TemplatePiece Make(string template, BlockPos pos, Rotation rotation) =>
        new(new TemplateSpot(template, pos, rotation), s_glowing, s_trapped, s_kept, DoubledDrops.Rule)
        {
            ChestLoot = Loot
        };
}
