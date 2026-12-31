using Arc.Api.Tool;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters.Bosses;

public sealed class Slider : DungeonBoss
{
    private const byte HitEvent = 71;
    private const byte CrumbleEvent = 72;
    private const double Health = 400.0;
    private const double Sight = 64.0;
    private const int NoticeOdds = 10;
    private const float LoudVolume = 2.5f;
    private const float CriticalShare = 0.25f;
    private const double Drag = 0.75;
    private const float FullTilt = 0.7f;
    private const float TiltPerHealth = 1.0f / 875.0f;
    private const float TiltFade = 0.7f;
    private const int Clouds = 16;
    private const double CloudHeight = 1.75;
    private const double CloudSpread = 1.5;
    private const string WrongToolKey = "gui.aether.slider.message.attack.invalid";
    private const string TitleKey = "gui.aether.slider.title";

    private static EntityDataAccessor<bool> s_isAwake;

    private readonly SliderDrive _drive;
    private float _tilt;
    private float _oldTilt;

    internal Slider(Level level) : base(level) => _drive = new SliderDrive(this);

    internal bool IsAwake
    {
        get => EntityData.Get(s_isAwake);
        private set => EntityData.Set(s_isAwake, value, true);
    }

    internal bool IsCritical => GetHealth() <= GetMaxHealth() * CriticalShare;

    internal Direction HitSide { get; private set; } = Direction.North;

    internal override MobKind Kind => DungeonBosses.Slider;

    internal static void DefineData() => s_isAwake =
        SynchedEntityData.DefineId(DungeonBosses.Slider.GameType, EntityType.Monster, EntityDataSerializers.Boolean);

    internal float GetTilt(float partialTicks) => Mth.Lerp(_oldTilt, _tilt, partialTicks);

    internal void Boom(SoundEvent sound) =>
        PlaySound(sound, LoudVolume, 1.0f / (Random.NextFloat() * 0.2f + 0.9f));

    private protected override string MakeName() =>
        BossNames.MakeTitled(Random, L10N.GetJavaString(TitleKey));

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isAwake, false);
    }

    public override void RegisterGoals() => TargetSelector.AddGoal(2,
        new NearestAttackableTargetGoal(this, typeof(Player), NoticeOdds, false, false, null, false, false), true);

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data,
        string dataString)
    {
        SetPos(Mth.Floor(X), Y, Mth.Floor(Z));
        return base.FinalizeMobSpawn(difficulty, data, dataString);
    }

    public override void Tick()
    {
        base.Tick();
        FaceNorth();
        _oldTilt = _tilt;
        _tilt *= TiltFade;
        if (Level.IsClientSide)
            return;
        if (!IsAwake || GetTarget() is Player { Abilities.Instabuild: true })
            SetTarget(null);
        Evaporate();
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        _drive.Tick();
    }

    public override void Travel(float xxa, float yya, float zza) => Move(MoverType.Self, Xd, Yd, Zd, false);

    public override bool Hurt(DamageSource source, float damage)
    {
        if (source.BypassInvulFlag)
        {
            Blame(source, damage);
            return base.Hurt(source, damage);
        }

        LivingEntity attacker = FindWorthyAttacker(source);
        if (attacker == null || !base.Hurt(source, damage) || GetHealth() <= 0.0f)
            return false;
        if (!IsFighting)
            Rouse();
        Xd *= Drag;
        Yd *= Drag;
        Zd *= Drag;
        Direction side = SliderPath.FindDirection(attacker.X - X, 0.0, attacker.Z - Z);
        Level.BroadcastEntityEvent(this, HitEvent, side.Data2D);
        Blame(source, damage);
        return true;
    }

    public override void Die(DamageSource source)
    {
        _drive.Reset();
        base.Die(source);
        if (!Level.IsClientSide)
            Level.BroadcastEntityEvent(this, CrumbleEvent, 0);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == HitEvent)
            TiltFrom(Direction.From2DDataValue(data));
        else if (@event == CrumbleEvent)
            Crumble();
        else
            base.HandleEntityEvent(@event, data);
    }

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
    }

    public override void Push(double x, double y, double z)
    {
    }

    public override bool IsPushable(Entity entity) => false;

    public override bool IsPushedByWater() => false;

    public override bool IsNoGravity() => true;

    public override bool IgnoreExplosion() => true;

    public override bool CanRide(Entity vehicle) => false;

    public override bool DisplayFireAnimation() => false;

    public override AABB GetCollideBox() => IsAwake ? null : BoundingBox;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean("Awake", IsAwake);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        IsAwake = tag.GetBoolean("Awake");
    }

    private protected override void Rouse()
    {
        base.Rouse();
        Boom(DungeonBosses.SliderAwaken);
        IsAwake = true;
    }

    private protected override void Rest()
    {
        _drive.Reset();
        IsAwake = false;
        base.Rest();
    }

    private LivingEntity FindWorthyAttacker(DamageSource source)
    {
        if (Level.IsClientSide || Level.GetDifficulty() == Difficulty.Peaceful)
            return null;
        Entity direct = source.GetDirectEntity();
        if (direct is LivingEntity attacker)
        {
            if (!CanBeFoughtBy(attacker))
                return null;
            ItemInstance held = attacker.GetMainHandItem();
            if (!held.IsEmpty() && ArcToolTags.Pickaxes.Contains(held.GetItem()))
                return attacker;
            Tell(attacker, WrongToolKey);
            return null;
        }

        if (direct == null || source.GetEntity() is not LivingEntity shooter || !CanBeFoughtBy(shooter))
            return null;
        direct.Xd = -direct.Xd;
        direct.Yd = -direct.Yd;
        direct.Zd = -direct.Zd;
        Tell(shooter, WrongToolKey);
        return null;
    }

    private void FaceNorth()
    {
        YRot = 0.0f;
        YRotO = 0.0f;
        YHeadRot = 0.0f;
        YHeadRotO = 0.0f;
        YBodyRot = 0.0f;
        YBodyRotO = 0.0f;
    }

    private void TiltFrom(Direction side)
    {
        HitSide = side;
        _tilt = FullTilt - GetHealth() * TiltPerHealth;
        _oldTilt = _tilt;
    }

    private void Crumble()
    {
        for (int i = 0; i < Clouds; i++)
            Level.AddParticle(ParticleType.ParticleExplode, X + Stray(), Y + CloudHeight + Stray(), Z + Stray(), 0.0,
                0.0, 0.0, System.Array.Empty<int>());
    }

    private double Stray() => (Random.NextFloat() - Random.NextFloat()) * CloudSpread;
}
