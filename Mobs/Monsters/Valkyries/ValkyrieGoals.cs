using System;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal static class ValkyrieGoals
{
    internal const double Stride = 0.5;

    private const double ChasePace = 0.65;
    private const double StrollPace = 0.5;
    private const float Gaze = 8.0f;

    internal static void Add(PathfinderMob mob, IValkyrie valkyrie, int lungePause)
    {
        mob.GoalSelector.AddGoal(1, new ValkyrieWarpGoal(mob, valkyrie), true);
        mob.GoalSelector.AddGoal(3, new ValkyrieLungeGoal(mob, valkyrie.Flight, ChasePace, lungePause), true);
        mob.GoalSelector.AddGoal(4, new MeleeAttackGoal(mob, ChasePace, true), true);
        mob.GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(mob, StrollPace), true);
        mob.GoalSelector.AddGoal(7, new LookAtPlayerGoal(mob, typeof(Player), Gaze, Gaze), true);
        mob.TargetSelector.AddGoal(2, new HurtByTargetGoal(mob, false, Array.Empty<ulong>()), true);
    }
}
