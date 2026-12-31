using ArcAether.Combat;
using ArcAether.Crystals;
using ArcAether.Mobs.Monsters.Dungeons;
using ArcAether.Time;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Commands.Chat;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters.Bosses;

public sealed class SunSpirit : DungeonBoss
{
    private const string HomeTag = "Home";
    private const string Lines = "gui.aether.sun_spirit.";
    private const string LastWords = "§b";
    private const string Threat = "§c";
    private const double Health = 500.0;
    private const double Stride = 0.35;
    private const float Sight = 40.0f;
    private const float Loudness = 3.0f;
    private const float TurnSpeed = 20.0f;
    private const int FrozenTicks = 175;
    private const float BurnDamage = 10.0f;
    private const int BurnSeconds = 8;
    private const double BurnDepth = 2.0;
    private const double BurnInset = 0.75;
    private const double CrystalReach = 0.1;
    private const double FlameDrop = -0.075;
    private const int Bright = 0xF000F0;

    private static EntityDataAccessor<bool> s_isFrozen;

    private readonly SunSpiritFlight _flight;
    private readonly SunSpiritFire _fire;
    private readonly SunSpiritSpeech _speech;
    private Vec3 _home;
    private int _frozenTicks;
    private bool _hasHinted;

    internal SunSpirit(Level level) : base(level)
    {
        MoveControl = new StillMoveControl(this);
        if (level.IsClientSide)
            return;
        _flight = new SunSpiritFlight(this);
        _fire = new SunSpiritFire(this);
        _speech = new SunSpiritSpeech(this);
    }

    internal bool IsFrozen
    {
        get => EntityData.Get(s_isFrozen);
        private set => EntityData.Set(s_isFrozen, value, true);
    }

    internal Vec3 Home => Room?.Origin ?? _home;

    internal override MobKind Kind => DungeonBosses.SunSpirit;

    private protected override SoundEvent SpeechSound => DungeonBosses.SunSpiritInteract;

    internal static void DefineData() => s_isFrozen =
        SynchedEntityData.DefineId(DungeonBosses.SunSpirit.GameType, EntityType.Monster, EntityDataSerializers.Boolean);

    internal void Say(string colour, string line) => Announce(colour + L10N.GetJavaString(Lines + line));

    internal void AcceptChallenge()
    {
        Rouse();
        PlaySound(DungeonBosses.SunSpiritActivate, 1.0f, GetVoicePitch());
    }

    private protected override string MakeName() => BossNames.MakeSunSpirit(Random);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isFrozen, false);
    }

    public override void RegisterGoals() =>
        GoalSelector.AddGoal(1, new LookAtPlayerGoal(this, typeof(Player), Sight, 1.0f), true);

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Stride);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data,
        string dataString)
    {
        _home = new Vec3(X, Y, Z);
        return base.FinalizeMobSpawn(difficulty, data, dataString);
    }

    public override void Tick()
    {
        base.Tick();
        if (GetHealth() > 0.0f && !IsFrozen)
        {
            if (Level.IsClientSide)
                Flicker();
            else
                BurnWhoeverIsBelow();
        }

        YRot += Mth.Clamp(Mth.WrapDegrees(YHeadRot - YRot), -TurnSpeed, TurnSpeed);
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        CatchIceCrystals();
        if (_frozenTicks > 0)
            --_frozenTicks;
        else if (IsFrozen)
            IsFrozen = false;
        _speech.Tick();
        _flight.Tick();
        _fire.Tick();
    }

    public override void Travel(float xxa, float yya, float zza) => Move(MoverType.Self, Xd, Yd, Zd, false);

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (Level.IsClientSide || IsFighting || hand != InteractionHand.MainHand)
            return false;
        if (CanBeFoughtBy(player) && _speech.Continue())
            PlaySound(SpeechSound, 1.0f, GetVoicePitch());
        return false;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        base.GetInteractTooltip(holder) ?? TalkPrompt;

    public override bool IsInvulnerableTo(DamageSource source)
    {
        if (Removed)
            return true;
        if (source.BypassInvulFlag)
            return false;
        return IsFrozen
            ? source.GetEntity() is not LivingEntity or SunSpirit
            : source.GetDirectEntity() is not IceCrystal;
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        bool isHurt = base.Hurt(source, amount);
        if (!Level.IsClientSide && isHurt && GetHealth() > 0.0f && source.GetDirectEntity() is IceCrystal &&
            source.GetEntity() is LivingEntity attacker)
            Freeze(attacker);
        return isHurt;
    }

    public override void Die(DamageSource source)
    {
        if (!Level.IsClientSide)
        {
            IsFrozen = true;
            Say(LastWords, "dead");
            if (Level is ServerLevel level && AetherClocks.Find(level) is { } clock)
            {
                clock.SetEternalDay(false);
                AetherClocks.Share(level, clock);
            }
        }

        base.Die(source);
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

    public override bool IsFireImmune() => true;

    public override bool DisplayFireAnimation() => false;

    public override bool IgnoreExplosion() => true;

    public override bool CanRide(Entity vehicle) => false;

    public override bool CanBeAffected(MobEffectInstance effectInstance) => false;

    public override float GetSoundVolume() => Loudness;

    public override int GetLightColor() => Bright;

    public override float GetBrightness() => 1.0f;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt("ChatLine", _speech.Line);
        if (_home == null)
            return;
        var home = new ListTag();
        home.Add(new DoubleTag(_home.X));
        home.Add(new DoubleTag(_home.Y));
        home.Add(new DoubleTag(_home.Z));
        tag.Put(HomeTag, home);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _speech.Line = tag.GetInt("ChatLine");
        ListTag home = tag.GetList(HomeTag, Tag.TagDouble);
        _home = home.Size() == 3
            ? new Vec3(home.GetDouble(0), home.GetDouble(1), home.GetDouble(2))
            : new Vec3(X, Y, Z);
    }

    internal override void Mourn(ServerPlayer player) =>
        ChatCommands.Reply(player, Threat + L10N.GetJavaString(Lines + "playerdeath"));

    private protected override void Rest()
    {
        base.Rest();
        Xd = 0.0;
        Yd = 0.0;
        Zd = 0.0;
    }

    private void Freeze(LivingEntity attacker)
    {
        if (!_hasHinted)
            Say(string.Empty, "message.attack.weakened");
        _hasHinted = true;
        IsFrozen = true;
        _frozenTicks = FrozenTicks;
        var minion = new FireMinion(Level);
        minion.MoveTo(X, Y, Z, YRot, 0.0f);
        minion.SetTarget(attacker);
        Level.AddEntity(minion);
    }

    private void CatchIceCrystals()
    {
        foreach (Entity entity in Level.GetEntities(this, BoundingBox.Grow(CrystalReach), null))
            if (entity is IceCrystal crystal)
                crystal.Strike(this);
    }

    private void BurnWhoeverIsBelow()
    {
        var reach = new AABB(BoundingBox.MinX + BurnInset, BoundingBox.MinY - BurnDepth, BoundingBox.MinZ + BurnInset,
            BoundingBox.MaxX - BurnInset, BoundingBox.MaxY, BoundingBox.MaxZ - BurnInset);
        foreach (Entity entity in Level.GetEntities(this, reach, null))
        {
            if (entity is not LivingEntity)
                continue;
            entity.Hurt(new AetherStrike("incineration", this, this).SetIsFire(), BurnDamage);
            entity.SetSecondsOnFire(BurnSeconds);
        }
    }

    private void Flicker() => Level.AddParticle(ParticleType.ParticleFlame,
        X + (Random.NextFloat() - 0.5f) * Random.NextFloat(), BoundingBox.MinY + Random.NextFloat() - 0.5,
        Z + (Random.NextFloat() - 0.5f) * Random.NextFloat(), 0.0, FlameDrop, 0.0, System.Array.Empty<int>());
}
