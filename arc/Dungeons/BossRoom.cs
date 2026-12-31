using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons;

internal sealed class BossRoom
{
    private const double WallThickness = 1.0;

    private readonly Vec3 _origin;
    private readonly AABB _bounds;
    private readonly AABB _interior;
    private readonly List<string> _players = new();

    internal BossRoom(Vec3 origin, AABB bounds)
    {
        _origin = origin;
        _bounds = bounds;
        _interior = bounds.Grow(-WallThickness, -WallThickness, -WallThickness);
    }

    internal Vec3 Origin => _origin;

    internal bool IsEmpty => _players.Count == 0;

    internal bool Contains(Entity entity) => Contains(_bounds, entity);

    internal bool Contains(BlockPos pos) => _bounds.Contains(new Vec3(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5));

    internal bool HoldsInside(Entity entity) => Contains(_interior, entity);

    internal bool Counts(Player player) => _players.Contains(player.GetUUID());

    internal void Watch(Level level, ServerBossEvent bar)
    {
        for (int i = _players.Count - 1; i >= 0; i--)
        {
            if (level.GetPlayerByUUID(_players[i]) is not { } player || player.IsAlive() && Contains(player))
                continue;
            _players.RemoveAt(i);
            bar.RemovePlayer(player);
        }

        foreach (Player player in level.Players)
        {
            if (!player.IsAlive() || !Contains(player) || Counts(player))
                continue;
            _players.Add(player.GetUUID());
            bar.AddPlayer(player, 0);
        }
    }

    internal void SetOpen(Level level, bool isOpen) => Change(level,
        state => state.GetBlock() is DoorwayBlock ? DoorwayBlock.Turn(state, isOpen) : null);

    internal void Unlock(Level level) => Change(level, DungeonStones.Unlock);

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutDouble("OriginX", _origin.X);
        tag.PutDouble("OriginY", _origin.Y);
        tag.PutDouble("OriginZ", _origin.Z);
        tag.PutDouble("MinX", _bounds.MinX);
        tag.PutDouble("MinY", _bounds.MinY);
        tag.PutDouble("MinZ", _bounds.MinZ);
        tag.PutDouble("MaxX", _bounds.MaxX);
        tag.PutDouble("MaxY", _bounds.MaxY);
        tag.PutDouble("MaxZ", _bounds.MaxZ);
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
            new AABB(tag.GetDouble("MinX"), tag.GetDouble("MinY"), tag.GetDouble("MinZ"), tag.GetDouble("MaxX"),
                tag.GetDouble("MaxY"), tag.GetDouble("MaxZ")));
        ListTag players = tag.GetList("Players", Tag.TagString);
        for (int i = 0; i < players.Size(); i++)
            room._players.Add(players.GetString(i));
        return room;
    }

    private static bool Contains(AABB box, Entity entity) => box.Contains(new Vec3(entity.X, entity.Y, entity.Z));

    private void Change(Level level, Func<BlockState, BlockState> convert)
    {
        for (int x = Mth.Floor(_bounds.MinX); x < _bounds.MaxX; x++)
        for (int y = Mth.Floor(_bounds.MinY); y < _bounds.MaxY; y++)
        for (int z = Mth.Floor(_bounds.MinZ); z < _bounds.MaxZ; z++)
        {
            var pos = new BlockPos(x, y, z);
            if (convert(level.GetBlockState(pos)) is { } state)
                level.SetBlock(pos, state, Block.UpdateAll, false);
        }
    }
}
