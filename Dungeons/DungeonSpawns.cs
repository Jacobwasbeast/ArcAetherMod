using ArcAether.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons;

internal static class DungeonSpawns
{
    private const float FullTurn = 360.0f;

    internal static Mob Place(MobKind kind, Level level, BlockPos pos) =>
        Place(kind, level, pos, level.Random.NextFloat() * FullTurn);

    internal static Mob Place(MobKind kind, Level level, BlockPos pos, float turn)
    {
        var mob = (Mob)EntityIO.NewEntity(kind.Id, level);
        mob.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, turn, 0.0f);
        mob.YHeadRot = turn;
        mob.YBodyRot = turn;
        mob.FinalizeMobSpawn(level.GetCurrentDifficultyAt(pos), null, string.Empty);
        level.AddEntity(mob);
        return mob;
    }
}
