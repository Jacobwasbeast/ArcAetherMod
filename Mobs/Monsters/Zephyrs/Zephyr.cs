using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Zephyrs;

public sealed class Zephyr : FlyingMob, IEnemy
{
    internal const int FullCharge = 20;

    private const double Health = 5.0;
    private const double Sight = 50.0;
    private const float Volume = 3.0f;
    private const int Experience = 5;
    private const int SpawnOdds = 11;
    private const int SkyRadius = 2;
    private const int VoidMargin = 2;
    private const float SwayPerTick = 0.015f;

    private static EntityDataAccessor<int> s_charge;

    private float _sway;
    private int _puff;

    public Zephyr(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(AetherMonsters.Zephyr.Width, AetherMonsters.Zephyr.Height);
        ExperienceReward = Experience;
        MoveControl = new FloatMoveControl(this);
    }

    internal int Charge
    {
        get => EntityData.Get(s_charge);
        set => EntityData.Set(s_charge, value, true);
    }

    private bool IsPuffing => Charge is > 0 and < FullCharge;

    internal static void DefineData() => s_charge = SynchedEntityData.DefineId(AetherMonsters.Zephyr.GameType,
        EntityType.FlyingMob, EntityDataSerializers.Int);

    public override ulong GetType() => AetherMonsters.Zephyr.GameType;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_charge, 0);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(5, new FloatAboutGoal(this), true);
        GoalSelector.AddGoal(7, new FloatFaceGoal(this), true);
        GoalSelector.AddGoal(7, new ZephyrShootGoal(this), true);
        TargetSelector.AddGoal(1, new FloatHuntGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override ResourceLocation GetDefaultLootTable() => AetherMonsters.Zephyr.Loot;

    public override SoundEvent GetAmbientSound() => AetherMonsters.Zephyr.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => AetherMonsters.Zephyr.Voice.Hurt;

    public override SoundEvent GetDeathSound() => AetherMonsters.Zephyr.Voice.Death;

    public override float GetSoundVolume() => Volume;

    public override int GetMaxSpawnClusterSize() => 1;

    public override bool CheckSpawnRules() => Level.GetDifficulty() != Difficulty.Peaceful &&
                                              Random.NextInt(SpawnOdds) == 0 && base.CheckSpawnRules() &&
                                              IsUnderOpenSky() && AetherMonsters.Sky.HasRoom(Level);

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide && (Level.GetDifficulty() == Difficulty.Peaceful || Y < -VoidMargin ||
                                    Y > Level.GetMaxBuildHeight()))
            Remove();
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide)
            return;
        _sway = (_sway + SwayPerTick) % MathF.Tau;
        _puff = IsPuffing ? _puff + 1 : 0;
    }

    internal float GetSway(float partialTicks) => _sway + SwayPerTick * partialTicks;

    internal float GetPuff(float partialTicks) => IsPuffing ? _puff + partialTicks : 0.0f;

    private bool IsUnderOpenSky()
    {
        BlockPos pos = new(this);
        for (int x = -SkyRadius; x <= SkyRadius; ++x)
        {
            for (int z = -SkyRadius; z <= SkyRadius; ++z)
            {
                if (!Level.CanSeeSky(pos.Offset(x, 0, z)))
                    return false;
            }
        }

        return true;
    }
}
