using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Animals;

public sealed class Aerbunny : AetherAnimal
{
    private const string SavedFear = "AfraidTime";
    private const double Health = 6.0;
    private const double HopSpeed = 0.28;
    private const float Sight = 6.0f;
    private const int StrollInterval = 80;
    private const double MostFall = -0.1;
    private const float DriftShare = 0.216f;
    private const int Puffed = 11;
    private const int PuffParticles = 5;
    private const byte PuffEvent = 70;
    private const double PuffLift = 0.25;
    private const double WearerLift = 0.05;
    private const double WearerPuffLift = 0.125;
    private const double FallBeforePuff = 1.1;
    private const int LeastFear = 100;
    private const int ExtraFear = 50;
    private const double TossPush = 5.0;
    private const double TossShare = 0.5;
    private const double TossLift = 0.5;
    private const double WearerSeat = 0.75;
    private const double HeadGap = 0.05;
    private const float FollowShare = 1.0f / 3.0f;
    private const double Skin = 0.001;

    private static readonly Bait s_bait = new("aerbunny");

    private static EntityDataAccessor<bool> s_isDropping;

    private int _puffs;
    private double? _fallStart;

    public Aerbunny(Level level) : base(level) => MoveControl = new HopControl(this);

    internal override MobKind Kind => AetherAnimals.Aerbunny;

    internal int Fear { get; private set; }

    private bool IsDropping => EntityData.Get(s_isDropping);

    private Player Wearer => Vehicle as Player;

    internal static void DefineData(ulong type) =>
        s_isDropping = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isDropping, false);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new BoltGoal(this, 1.3), true);
        GoalSelector.AddGoal(2, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new TemptGoal(this, 1.2, s_bait.Items, false), true);
        GoalSelector.AddGoal(4, new LookAtPlayerGoal(this, typeof(Player), Sight), true);
        GoalSelector.AddGoal(5, new FallStrollGoal(this, 1.0, StrollInterval), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(HopSpeed);
    }

    public override void Tick()
    {
        base.Tick();
        if (!IsDropping)
            Yd = System.Math.Max(Yd, MostFall);
        else if (OnGround && !Level.IsClientSide)
            SetDropping(false);
        if (_puffs > 0)
            _puffs--;
        if (Wearer is { } wearer)
            Carry(wearer);
    }

    public override void AiStep()
    {
        FlyingSpeed = GetSpeed() * DriftShare;
        base.AiStep();
        if (Fear > 0)
            Fear--;
    }

    public override void BaseTick()
    {
        base.BaseTick();
        if (IsAlive() && Vehicle is { } vehicle && vehicle.IsUnderLiquid(Material.Water))
            StopRiding();
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        bool isHandled = base.MobInteract(player, hand);
        bool isOthers = Wearer is { } wearer && wearer != player;
        if (isOthers || IsBaby() || (isHandled && !player.IsSneaking()) || base.IsInWall())
            return isHandled;
        if (Vehicle != null)
            Drop(player);
        else if (StartRiding(player) && !Level.IsClientSide)
            PlaySound(AetherAnimals.Lift, 1.0f, (Random.NextFloat() - Random.NextFloat()) * 0.2f + 1.0f);
        return true;
    }

    public override bool StartRiding(Entity vehicle, bool force)
    {
        bool isRiding = base.StartRiding(vehicle, force);
        if (isRiding && !Level.IsClientSide && Wearer is { } wearer)
            AerbunnyKeeper.Keep(wearer, this);
        return isRiding;
    }

    public override void StopRiding()
    {
        if (!Level.IsClientSide && Wearer is { } wearer)
            AerbunnyKeeper.Release(wearer);
        base.StopRiding();
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        base.GetInteractTooltip(holder) ?? (IsBaby() ? null : StringId.TooltipsPickupGeneric);

    public override bool Hurt(DamageSource source, float amount)
    {
        bool isHurt = base.Hurt(source, amount);
        if (isHurt && source.GetEntity() is Player)
            Fear = LeastFear + Random.NextInt(ExtraFear);
        return isHurt;
    }

    public override bool IsInvulnerableTo(DamageSource source) =>
        (Vehicle != null && Vehicle == source.GetEntity()) || base.IsInvulnerableTo(source);

    public override bool IsInWall() => !IsPassenger() && base.IsInWall();

    public override bool IsPickable()
    {
        if (Wearer is not { } wearer)
            return base.IsPickable();
        Vec3 view = wearer.GetViewVector(1.0f);
        return wearer.BoundingBox.Expand(view.X, view.Y, view.Z).Contains(new Vec3(X, Y + BbHeight, Z));
    }

    public override double GetRidingHeight()
    {
        if (Wearer is not { } wearer)
            return base.GetRidingHeight();
        return wearer.BbHeight * (1.0 - WearerSeat) + (wearer.IsCrouching() ? 0.0 : HeadGap);
    }

    public override void CheckDespawn()
    {
        if (Vehicle == null)
            base.CheckDespawn();
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event != PuffEvent)
        {
            base.HandleEntityEvent(@event, data);
            return;
        }

        _puffs = Puffed;
        Mobs.Puffs.Surround(this, PuffParticles);
    }

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner) => new Aerbunny(Level);

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(SavedFear, Fear);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Fear = tag.GetInt(SavedFear);
    }

    internal float GetPuffs(float partialTicks) => _puffs == 0 ? 0.0f : _puffs - partialTicks;

    internal void Puff() => Level.BroadcastEntityEvent(this, PuffEvent, 0);

    internal bool TryLift(Player wearer)
    {
        if (!wearer.Jumping || wearer.Yd > 0.0 || !(Y < _fallStart - FallBeforePuff))
            return false;
        wearer.Yd = WearerPuffLift;
        _fallStart = null;
        return true;
    }

    internal void HopInAir()
    {
        if (Yd < 0.0)
            Puff();
        Yd = PuffLift;
    }

    private void SetDropping(bool isDropping) => EntityData.Set(s_isDropping, isDropping, true);

    private void Drop(Player player)
    {
        StopRiding();
        if (!Level.IsClientSide)
            SetDropping(true);
        Xd = player.Xd * TossPush;
        Yd = player.Yd * TossShare + TossLift;
        Zd = player.Zd * TossPush;
    }

    private void Carry(Player wearer)
    {
        if (wearer.IsSpectator() || wearer.IsFallFlying())
        {
            StopRiding();
            return;
        }

        YRot = Mth.Lerp(FollowShare, wearer.YRot, wearer.YRotO);
        XRot = Mth.Lerp(FollowShare, wearer.XRot, wearer.XRotO);
        YBodyRot = YRot;
        YHeadRot = YRot;
        wearer.FallDistance = 0.0f;
        Pilots.KeepAloft(wearer);
        bool isSwimming = wearer.IsInWater() || wearer.IsInLava();
        if (!wearer.OnGround)
        {
            if (!wearer.Abilities.Flying && !isSwimming && !wearer.HasEffect(MobEffects.SlowFalling))
                wearer.Yd += WearerLift;
            if (wearer.Yd <= 0.0)
                _fallStart ??= Y;
        }

        if (wearer.OnGround || isSwimming || IsBrushing(wearer.BoundingBox.Grow(-Skin)))
            _fallStart = null;
    }

    private bool IsBrushing(AABB bounds)
    {
        for (int x = Mth.Floor(bounds.MinX); x <= Mth.Floor(bounds.MaxX); x++)
        {
            for (int y = Mth.Floor(bounds.MinY); y <= Mth.Floor(bounds.MaxY); y++)
            {
                for (int z = Mth.Floor(bounds.MinZ); z <= Mth.Floor(bounds.MaxZ); z++)
                {
                    if (!Level.IsEmptyBlock(new BlockPos(x, y, z)))
                        return true;
                }
            }
        }

        return false;
    }
}
