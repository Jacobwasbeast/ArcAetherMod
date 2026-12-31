using ArcAether.Mobs;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons;

public sealed class TrappedBlock : Block
{
    private const double Reach = 3.0;
    private const float Volume = 0.5f;
    private const float Range = 16.0f;

    private readonly MobKind _mob;

    internal TrappedBlock(Block facade, MobKind mob) : base(facade.Material)
    {
        Facade = facade;
        _mob = mob;
    }

    internal Block Facade { get; }

    public override void StepOn(Level level, BlockPos pos, Entity entity)
    {
        if (level.IsClientSide || entity is not Player player)
            return;
        level.SetBlockAndUpdate(pos, Facade.DefaultBlockState);
        DungeonSpawns.Place(_mob, level, FindRoomAhead(level, pos, player));
        level.PlaySound(null, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, AetherDungeons.TrapTrigger, SoundSource.Blocks,
            Volume, level.Random.NextFloat() * 0.1f + 0.9f, Range);
    }

    private static BlockPos FindRoomAhead(Level level, BlockPos pos, Player player)
    {
        float turn = player.YRot * Mth.DegToRad;
        var ahead = new Vec3(pos.X + 0.5 - Mth.Sin(turn) * Reach, pos.Y + 1.0,
            pos.Z + 0.5 + Mth.Cos(turn) * Reach);
        HitResult hit = level.Clip(new Vec3(player.X, player.Y, player.Z), ahead, false, true, false, false, null,
            false);
        return hit == null || hit.Type != HitResultType.Block
            ? new BlockPos(ahead.X, ahead.Y, ahead.Z)
            : hit.AsBlockPos.Relative(hit.Direction);
    }
}
