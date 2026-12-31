using System;
using System.Collections.Generic;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons;

internal sealed class BossRoom
{
    private const double WallThickness = 1.0;

    private readonly Vec3 _origin;
    private readonly AABB _bounds;
    private readonly AABB _interior;
    private readonly AABB _dungeon;
    private readonly List<string> _players = new();

    internal BossRoom(Vec3 origin, AABB bounds, AABB dungeon)
    {
        _origin = origin;
        _bounds = bounds;
        _interior = AABB.NewPermanent(bounds.Grow(-WallThickness));
        _dungeon = dungeon;
    }

    internal Vec3 Origin => _origin;

    internal AABB Bounds => _bounds;

    internal bool IsEmpty => _players.Count == 0;

    internal bool Contains(Entity entity) => Contains(_bounds, entity);

    internal bool Contains(BlockPos pos) => _bounds.Contains(new Vec3(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5));

    internal bool HoldsInside(Entity entity) => Contains(_interior, entity);

    internal bool Counts(Player player) => _players.Contains(player.GetUUID());

    internal void Watch(DungeonBoss boss, ServerBossEvent bar)
    {
        for (int i = _players.Count - 1; i >= 0; i--)
        {
            if (boss.Level.GetPlayerByUUID(_players[i]) is not { } player || player.IsAlive() && Contains(player))
                continue;
            _players.RemoveAt(i);
            bar.RemovePlayer(player);
            if (!player.IsAlive())
                boss.Mourn((ServerPlayer)player);
        }

        foreach (Player player in boss.Level.Players)
        {
            if (!player.IsAlive() || !Contains(player) || Counts(player))
                continue;
            _players.Add(player.GetUUID());
            bar.AddPlayer(player, 0);
        }
    }

    internal void SetOpen(Level level, bool isOpen) => Change(level, _bounds,
        state => state.GetBlock() is DoorwayBlock ? DoorwayBlock.Turn(state, isOpen) : null);

    internal void Unlock(Level level) => Change(level, _dungeon, DungeonStones.Unlock);

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutDouble("OriginX", _origin.X);
        tag.PutDouble("OriginY", _origin.Y);
        tag.PutDouble("OriginZ", _origin.Z);
        tag.Put("Room", SaveBox(_bounds));
        tag.Put("Dungeon", SaveBox(_dungeon));
        var players = new ListTag();
        foreach (string player in _players)
            players.Add(new StringTag(player));
        tag.Put("Players", players);
        return tag;
    }

    internal static BossRoom Load(CompoundTag tag)
    {
        var room = new BossRoom(
            new Vec3(tag.GetDouble("OriginX"), tag.GetDouble("OriginY"), tag.GetDouble("OriginZ")),
            LoadBox(tag.GetCompound("Room")), LoadBox(tag.GetCompound("Dungeon")));
        ListTag players = tag.GetList("Players", Tag.TagString);
        for (int i = 0; i < players.Size(); i++)
            room._players.Add(players.GetString(i));
        return room;
    }

    private static bool Contains(AABB box, Entity entity) =>
        entity.X >= box.MinX && entity.X < box.MaxX && entity.Y >= box.MinY && entity.Y < box.MaxY &&
        entity.Z >= box.MinZ && entity.Z < box.MaxZ;

    private static CompoundTag SaveBox(AABB box)
    {
        var tag = new CompoundTag();
        tag.PutDouble("MinX", box.MinX);
        tag.PutDouble("MinY", box.MinY);
        tag.PutDouble("MinZ", box.MinZ);
        tag.PutDouble("MaxX", box.MaxX);
        tag.PutDouble("MaxY", box.MaxY);
        tag.PutDouble("MaxZ", box.MaxZ);
        return tag;
    }

    private static AABB LoadBox(CompoundTag tag) => new(tag.GetDouble("MinX"), tag.GetDouble("MinY"),
        tag.GetDouble("MinZ"), tag.GetDouble("MaxX"), tag.GetDouble("MaxY"), tag.GetDouble("MaxZ"));

    private static void Change(Level level, AABB box, Func<BlockState, BlockState> convert)
    {
        for (int x = Mth.Floor(box.MinX); x < box.MaxX; x++)
        for (int y = Mth.Floor(box.MinY); y < box.MaxY; y++)
        for (int z = Mth.Floor(box.MinZ); z < box.MaxZ; z++)
        {
            var pos = new BlockPos(x, y, z);
            if (convert(level.GetBlockState(pos)) is { } state)
                level.SetBlock(pos, state, Block.UpdateAll, false);
        }
    }
}
