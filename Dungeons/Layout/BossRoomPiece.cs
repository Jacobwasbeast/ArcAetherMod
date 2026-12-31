using ArcAether.Dungeons.Templates;
using ArcAether.Mobs;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Layout;

internal sealed class BossRoomPiece : TemplatePiece
{
    private const string TreasureMarker = "Treasure Chest";

    private readonly DungeonKind _kind;
    private readonly MobKind _boss;
    private readonly Vec3 _bossSpot;

    internal BossRoomPiece(TemplateSpot spot, DungeonKind kind, MobKind boss, Vec3 bossSpot,
        params BlockChange[] changes) : base(spot, changes)
    {
        _kind = kind;
        _boss = boss;
        _bossSpot = spot.Find(bossSpot);
    }

    internal BoundingBox Dungeon { get; set; }

    internal override void Build(Level level, BoundingBox clip, Random random)
    {
        base.Build(level, clip, random);
        if (clip.IsInside(new BlockPos(_bossSpot.X, _bossSpot.Y, _bossSpot.Z)))
            PlaceBoss(level);
    }

    private protected override void Furnish(Level level, string marker, BlockPos pos, Random random)
    {
        if (marker == TreasureMarker && level.GetBlockEntity(pos.Below()) is TreasureChestBlockEntity chest)
            chest.Fill(_kind, _kind.Reward, random.NextLong());
    }

    private static AABB Surround(BoundingBox box) =>
        new(box.X0, box.Y0, box.Z0, box.X1 + 1.0, box.Y1 + 1.0, box.Z1 + 1.0);

    private void PlaceBoss(Level level)
    {
        var boss = (DungeonBoss)EntityIO.NewEntity(_boss.Id, level);
        boss.MoveTo(_bossSpot.X, _bossSpot.Y, _bossSpot.Z, Facing.ToYRot(), 0.0f);
        boss.FinalizeMobSpawn(level.GetCurrentDifficultyAt(new BlockPos(boss)), null, string.Empty);
        AABB room = Surround(Box);
        boss.Settle(new BossRoom(new Vec3(boss.X, boss.Y, boss.Z), room, Dungeon == null ? room : Surround(Dungeon)));
        level.AddEntity(boss);
    }
}
