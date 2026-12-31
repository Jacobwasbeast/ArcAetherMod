using System;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal sealed class ValkyrieFlight
{
    private const float AirControl = 0.216f;
    private const double PeakSpeed = 0.2;
    private const double LeastPull = 0.07;
    private const double MostPull = 0.09;
    private const int PeakMemory = 3;
    private const int LongestDrop = 5;

    private static readonly Tag<Block> s_landing = TagRegistry.Block(AetherRegistry.Id("valkyrie_teleportable_on"));

    private readonly Mob _mob;
    private readonly EntityDataAccessor<bool> _isGrounded;
    private readonly double _lift;
    private double _lastYd;
    private int _sincePeak = PeakMemory;
    private int _lungePause;

    internal ValkyrieFlight(Mob mob, EntityDataAccessor<bool> isGrounded, double lift)
    {
        _mob = mob;
        _isGrounded = isGrounded;
        _lift = lift;
    }

    internal bool IsGrounded
    {
        get => _mob.EntityData.Get(_isGrounded);
        set => _mob.EntityData.Set(_isGrounded, value, true);
    }

    internal bool CanLunge => !_mob.OnGround && _lungePause <= 0;

    internal bool HasJustPeaked => _sincePeak < PeakMemory;

    internal void RestAfterLunge(int ticks) => _lungePause = ticks;

    internal void ForgetPeak() => _sincePeak = PeakMemory;

    internal void Tick()
    {
        if (_mob.OnGround)
            IsGrounded = true;
        else if (Math.Abs(_mob.Yd - _lastYd) is > LeastPull and < MostPull)
            _mob.Yd += _lift;
        if (_lungePause > 0)
            _lungePause--;
    }

    internal void PrepareToMove()
    {
        _mob.FlyingSpeed = _mob.GetSpeed() * AirControl;
        _lastYd = _mob.Yd;
    }

    internal void FinishMove()
    {
        if (_lastYd >= PeakSpeed && _mob.Yd < PeakSpeed)
            _sincePeak = 0;
        else if (_sincePeak < PeakMemory)
            _sincePeak++;
    }

    internal bool AppearNear(Entity target, double distance, AABB room)
    {
        float x = _mob.Random.NextFloat() - 0.5f;
        float z = _mob.Random.NextFloat() - 0.5f;
        float length = Mth.Sqrt(x * x + z * z);
        if (length <= 0.0f)
            return false;
        double toX = target.X + x / length * distance;
        double toY = target.Y;
        double toZ = target.Z + z / length * distance;
        if (room == null)
            return CanLandAt(new BlockPos(toX, toY, toZ)) && Appear(toX, toY, toZ);
        return Appear(Math.Clamp(toX, room.MinX + 1.0, room.MaxX - 1.0),
            Math.Clamp(toY, room.MinY + 1.0, room.MaxY - 1.0), Math.Clamp(toZ, room.MinZ + 1.0, room.MaxZ - 1.0));
    }

    internal bool Appear(double x, double y, double z)
    {
        Level level = _mob.Level;
        var feet = new BlockPos(x, y, z);
        if (!level.HasChunkAt(feet))
            return false;
        while (!level.GetBlockState(feet.Below()).GetMaterial().BlocksMotion())
        {
            feet = feet.Below();
            y -= 1.0;
            if (feet.Y <= 0)
                return false;
        }

        AABB box = _mob.BoundingBox.Move(x - _mob.X, y - _mob.Y, z - _mob.Z);
        if (level.GetCollisionAABBs(_mob, box, false, false, false).Count > 0 || level.ContainsAnyLiquid(box))
            return false;
        _mob.TeleportTo(x, y, z);
        _mob.GetNavigation().Stop();
        level.BroadcastEntityEvent(_mob, Puffs.EventId, 0);
        return true;
    }

    private bool CanLandAt(BlockPos pos)
    {
        for (int i = 0; i < LongestDrop && !_mob.Level.GetBlockState(pos).GetMaterial().BlocksMotion(); i++)
            pos = pos.Below();
        return s_landing.Contains(_mob.Level.GetBlockState(pos).GetBlock());
    }
}
