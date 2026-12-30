using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Animals;

public sealed class Aerwhale : FlyingMob
{
    private const double Health = 20.0;
    private const float Volume = 2.0f;
    private const int MostExperience = 3;
    private const int SpawnChance = 40;
    private const int DimLight = 8;
    private const double DrawnSize = 3.0;

    private static readonly Crowd s_crowd = new(1);

    private static EntityDataAccessor<float> s_pitch;
    private static EntityDataAccessor<float> s_heading;

    private float _lastPitch;

    public Aerwhale(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(AetherAnimals.Aerwhale.Width, AetherAnimals.Aerwhale.Height);
        LookControl = new StillLookControl(this);
        MoveControl = new CruiseControl(this);
    }

    internal float Pitch => EntityData.Get(s_pitch);

    internal float Heading => EntityData.Get(s_heading);

    internal static void DefineData(MobKind kind)
    {
        s_pitch = SynchedEntityData.DefineId(kind.GameType, EntityType.Mob, EntityDataSerializers.Float);
        s_heading = SynchedEntityData.DefineId(kind.GameType, EntityType.Mob, EntityDataSerializers.Float);
        s_crowd.Add(kind);
    }

    public override ulong GetType() => AetherAnimals.Aerwhale.GameType;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_pitch, 0.0f);
        EntityData.Define(s_heading, 0.0f);
    }

    public override void RegisterGoals() => GoalSelector.AddGoal(1, new CourseGoal(this), true);

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
    }

    public override void Tick()
    {
        _lastPitch = Pitch;
        base.Tick();
    }

    public override void AiStep()
    {
        base.AiStep();
        XRot = Pitch;
        YRot = Heading;
        YBodyRot = Heading;
        YHeadRot = Heading;
    }

    public override bool CheckSpawnRules()
    {
        var pos = new BlockPos(this);
        return base.CheckSpawnRules() && Random.NextInt(SpawnChance) == 0 && !IsInWater() &&
               Level.GetRawBrightness(pos) > DimLight && IsUnderSky(pos) && s_crowd.HasRoom(Level);
    }

    public override int GetMaxSpawnClusterSize() => 1;

    public override int GetExperienceReward(Player player) => 1 + Random.NextInt(MostExperience);

    public override ResourceLocation GetDefaultLootTable() => AetherAnimals.Aerwhale.Loot;

    public override SoundEvent GetAmbientSound() => AetherAnimals.Aerwhale.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => AetherAnimals.Aerwhale.Voice.Death;

    public override SoundEvent GetDeathSound() => AetherAnimals.Aerwhale.Voice.Death;

    public override float GetSoundVolume() => Volume;

    public override bool IsOnFire() => false;

    public override AABB GetBoundingBoxForCulling() => BoundingBox.Grow(DrawnSize);

    internal float GetPitch(float partialTicks) => Mth.Lerp(partialTicks, _lastPitch, Pitch);

    internal void Head(float pitch, float heading)
    {
        EntityData.Set(s_pitch, Mth.WrapDegrees(pitch), true);
        EntityData.Set(s_heading, Mth.WrapDegrees(heading), true);
    }

    private bool IsUnderSky(BlockPos pos)
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                if (!Level.CanSeeSky(pos.Offset(x, 0, z)))
                    return false;
            }
        }

        return true;
    }
}
