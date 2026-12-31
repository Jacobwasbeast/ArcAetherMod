using ArcAether.Mobs.Goals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Whirlwinds;

public abstract class Whirlwind : DaylightMonster
{
    private const string SavedHeading = "Movement Angle";
    private const string SavedCurve = "Movement Curve";
    private const string SavedLife = "Life Left";
    private const string SavedColour = "Color";
    private const double Health = 10.0;
    private const double RoamSpeed = 0.025;
    private const double Sight = 16.0;
    private const int BrightLight = 12;
    private const int TargetOdds = 10;
    private const int ShortestLife = 512;
    private const int CrowdedWear = 50;
    private const int StuckPerTick = 4;
    private const int MostStuck = 40;
    private const int JunkWait = 128;
    private const int JunkOdds = 4;
    private const float JunkVolume = 0.5f;
    private const float FullTurn = 360.0f;
    private const float MostCurve = 0.1f;
    private const double SpeckRise = 0.125;
    private const double SpeckSpread = 0.25;
    private const double SpeckSpeed = 0.75;

    private static EntityDataAccessor<int> s_colour;

    private readonly int[] _source;

    private int _life;
    private int _junkTicks;
    private int _stuck;

    protected Whirlwind(Level level) : base(level)
    {
        _source = new[] { Id };
        Heading = Random.NextFloat() * FullTurn;
        Curve = (Random.NextFloat() - Random.NextFloat()) * MostCurve;
    }

    internal float Heading { get; set; }

    internal float Curve { get; private set; }

    internal int Colour
    {
        get => EntityData.Get(s_colour);
        set => EntityData.Set(s_colour, value, true);
    }

    internal virtual bool StopsAtTarget => false;

    protected virtual int FirstColour => 0;

    protected abstract int Specks { get; }

    protected abstract ParticleType Speck { get; }

    protected abstract ResourceLocation Junk { get; }

    protected override int DarkestLight => BrightLight;

    internal static void DefineData(ulong type) =>
        s_colour = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_colour, FirstColour);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(2, new WhirlwindRoamGoal(this), true);
        TargetSelector.AddGoal(2,
            new NearestAttackableTargetGoal(this, typeof(Player), TargetOdds, false, false,
                new PreyFilter(prey => prey is Player { Abilities.Invulnerable: false }), false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(RoamSpeed);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData group, string name)
    {
        _life = NewLifetime();
        return base.FinalizeMobSpawn(difficulty, group, name);
    }

    public override bool CheckSpawnRules() => base.CheckSpawnRules() && AetherMonsters.Surface.HasRoom(Level);

    public override int GetMaxSpawnClusterSize() => 1;

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide && (--_life <= 0 || IsInWater() || IsInLava()))
            Remove();
    }

    public override void AiStep()
    {
        if (Level.IsClientSide)
            Swirl();
        else
            TickPath();
        base.AiStep();
        if (WhirlwindPull.Drag(this) && !Level.IsEmptyBlock(new BlockPos(this)))
            _life -= CrowdedWear;
    }

    public override bool Hurt(DamageSource source, float damage) => false;

    public override bool OnLadder() => HorizontalCollision;

    public override bool CanRide(Entity vehicle) => false;

    public override bool CanBeLeashed(Player player) => false;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutFloat(SavedHeading, Heading);
        tag.PutFloat(SavedCurve, Curve);
        tag.PutInt(SavedLife, _life);
        tag.PutInt(SavedColour, Colour);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        if (tag.Contains(SavedHeading))
            Heading = tag.GetFloat(SavedHeading);
        if (tag.Contains(SavedCurve))
            Curve = tag.GetFloat(SavedCurve);
        if (tag.Contains(SavedLife))
            _life = tag.GetInt(SavedLife);
        if (tag.Contains(SavedColour))
            Colour = tag.GetInt(SavedColour);
    }

    protected virtual int NewLifetime() => ShortestLife + Random.NextInt(ShortestLife);

    private void TickPath()
    {
        if (VerticalCollision && !OnGround)
            _stuck += StuckPerTick;
        else if (_stuck > 0)
            --_stuck;
        if (_stuck > MostStuck)
            _life = 0;
        if (GetTarget() == null || ++_junkTicks < JunkWait)
            return;
        _junkTicks = 0;
        if (Random.NextInt(JunkOdds) == 0)
            ThrowJunk();
    }

    private void ThrowJunk()
    {
        LootTableContext context = new LootTableContextBuilder(Level).WithLootedEntity(this).Build();
        foreach (ItemInstance stack in Level.LootTables.Get(Junk).GetRandomItems(Random, context))
        {
            PlaySound(AetherMonsters.WhirlwindDrop, JunkVolume, 1.0f);
            if (!stack.IsEmpty())
                SpawnAtLocation(stack, 1.0f);
        }
    }

    private void Swirl()
    {
        _source[0] = Id;
        for (int i = 0; i < Specks; ++i)
        {
            float angle = Random.NextFloat() * FullTurn * Mth.DegToRad;
            Level.AddParticle(Speck, X + Random.NextDouble() * SpeckSpread, Y + BbHeight - SpeckRise,
                Z + Random.NextDouble() * SpeckSpread, -Mth.Sin(angle) * SpeckSpeed, SpeckRise,
                Mth.Cos(angle) * SpeckSpeed, _source);
        }
    }
}
