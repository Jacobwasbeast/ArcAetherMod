using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Goals;

internal sealed class GrazeGoal : Goal
{
    private const int EveryControl = 7;
    private const int YoungOdds = 50;
    private const int GrownOdds = 1000;
    private const int BiteTick = 4;

    private readonly Mob _mob;

    internal GrazeGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(EveryControl);
    }

    internal static int Length => 40;

    internal int TicksLeft { get; private set; }

    public override string GetName() => "Graze";

    public override bool CanUse()
    {
        if (_mob.GetRandom().NextInt(_mob.IsBaby() ? YoungOdds : GrownOdds) != 0)
            return false;
        var pos = new BlockPos(_mob);
        return IsShortGrass(pos) || IsTurf(pos.Below());
    }

    public override bool CanContinueToUse() => TicksLeft > 0;

    public override void Start()
    {
        TicksLeft = Length;
        _mob.Level.BroadcastEntityEvent(_mob, (byte)EntityEvent.EatGrass, 0);
        _mob.GetNavigation().Stop();
    }

    public override void Stop() => TicksLeft = 0;

    public override void Tick()
    {
        TicksLeft = System.Math.Max(0, TicksLeft - 1);
        if (TicksLeft == BiteTick)
            Bite(new BlockPos(_mob));
    }

    private void Bite(BlockPos pos)
    {
        bool isShortGrass = IsShortGrass(pos);
        BlockPos below = pos.Below();
        if (!isShortGrass && !IsTurf(below))
            return;
        if (_mob.Level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing))
        {
            if (isShortGrass)
                _mob.Level.DestroyBlock(pos, false);
            else
                Strip(below);
        }

        _mob.Ate();
    }

    private void Strip(BlockPos pos)
    {
        BlockState turf = _mob.Level.GetBlockState(pos);
        _mob.Level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(turf));
        _mob.Level.SetBlock(pos,
            AetherGround.Dirt.DefaultBlockState.SetValue(DoubleDrops.Property, turf.GetValue(DoubleDrops.Property)),
            (int)UpdateFlag.Clients, false);
    }

    private bool IsShortGrass(BlockPos pos) => _mob.Level.GetBlockState(pos).GetBlock() == Blocks.Grass;

    private bool IsTurf(BlockPos pos) => _mob.Level.GetBlockState(pos).GetBlock() == AetherGround.Grass;
}
