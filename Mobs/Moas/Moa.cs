using System;
using Arc.Api.Tags;
using ArcAether.Effects;
using ArcAether.Mobs.Animals;
using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Monsters;
using ArcAether.Mobs.Monsters.Swets;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Moas;

public sealed class Moa : GlidingAnimal, IWingedBird
{
    internal const string SavedBreed = "MoaType";
    internal const string SavedGrown = "PlayerGrown";

    private const string SavedYoung = "IsBaby";
    private const string SavedJumps = "RemainingJumps";
    private const string SavedHunger = "Hungry";
    private const string SavedMeals = "AmountFed";
    private const string SavedSitting = "Sitting";
    private const string SavedLeader = "Following";
    private const double Health = 35.0;
    private const double Sight = 16.0;
    private const double Strength = 5.0;
    private const float WalkSpeed = 0.155f;
    private const float RiddenDrift = 0.45f;
    private const float FreeDrift = 0.025f;
    private const float Watch = 6.0f;
    private const double GroundLeap = 0.95;
    private const double AirLeap = 0.9;
    private const double WaterLeap = 0.35;
    private const int LeapRest = 10;
    private const int LeapPuffs = 20;
    private const double StandingSeat = 0.9;
    private const double SittingSeat = 0.825;
    private const int HealingOdds = 900;
    private const float MealHealing = 5.0f;
    private const int HungerOdds = 2000;
    private const int AngerOdds = 10;
    private const int Meals = 3;
    private const int HuntOdds = 10;
    private const int GrowthStep = 8000;
    private const float Half = 0.5f;

    private static readonly Tag<Item> s_food = TagRegistry.Item(AetherRegistry.Id("moa_food_items"));

    private static EntityDataAccessor<int> s_breed;
    private static EntityDataAccessor<int> s_jumps;
    private static EntityDataAccessor<bool> s_isHungry;
    private static EntityDataAccessor<bool> s_isGrown;
    private static EntityDataAccessor<bool> s_isSitting;

    private readonly EggLaying _eggs = new();
    private readonly FlapSound _flaps = new();
    private int _meals;
    private int _leapRest;

    public Moa(Level level) : base(level)
    {
    }

    BirdWings IWingedBird.Wings => Wings;

    internal BirdWings Wings { get; } = new();

    internal string Followed { get; private set; }

    internal override MobKind Kind => AetherAnimals.Moa;

    internal MoaBreed Breed
    {
        get => MoaBreeds.All[EntityData.Get(s_breed)];
        set => EntityData.Set(s_breed, MoaBreeds.IndexOf(value), true);
    }

    internal int Jumps
    {
        get => EntityData.Get(s_jumps);
        private set => EntityData.Set(s_jumps, value, true);
    }

    internal bool IsHungry
    {
        get => EntityData.Get(s_isHungry);
        private set => EntityData.Set(s_isHungry, value, true);
    }

    internal bool IsPlayerGrown
    {
        get => EntityData.Get(s_isGrown);
        set => EntityData.Set(s_isGrown, value, true);
    }

    internal bool IsSitting
    {
        get => EntityData.Get(s_isSitting);
        private set
        {
            EntityData.Set(s_isSitting, value, true);
            UpdateSize(IsBaby());
        }
    }

    private bool IsGuarding => Followed == null && IsPlayerGrown && !IsBaby();

    protected override double SeatDepth => IsSitting ? SittingSeat : StandingSeat;

    protected override double LeapSpeed => OnGround ? GroundLeap : IsAfloat ? WaterLeap : AirLeap;

    protected override bool CanLeap => !IsSitting && (OnGround || IsAfloat || (Jumps > 0 && _leapRest == 0));

    protected override float RiddenSpeed => IsSitting ? 0.0f : Pace * WalkSpeed;

    protected override float DriftSpeed => RiddenSpeed * (Rider == null ? FreeDrift : RiddenDrift);

    internal static new void DefineData(ulong type)
    {
        SaddledAnimal.DefineData(type);
        s_breed = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Int);
        s_jumps = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Int);
        s_isHungry = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
        s_isGrown = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
        s_isSitting = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_breed, 0);
        EntityData.Define(s_jumps, MoaBreeds.All[0].Jumps);
        EntityData.Define(s_isHungry, false);
        EntityData.Define(s_isGrown, false);
        EntityData.Define(s_isSitting, false);
    }

    public override void RegisterGoals()
    {
        SetPathfindingMalus(BlockPathTypes.DangerFire, -1.0f);
        SetPathfindingMalus(BlockPathTypes.DamageFire, -1.0f);
        SetPathfindingMalus(BlockPathTypes.DangerOther, -1.0f);
        SetPathfindingMalus(BlockPathTypes.DamageOther, -1.0f);
        SetPathfindingMalus(BlockPathTypes.Lava, -1.0f);
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 0.65), true);
        GoalSelector.AddGoal(2, new MoaFollowGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new MoaFightGoal(this, 1.0), true);
        GoalSelector.AddGoal(4, new FallStrollGoal(this, 0.35), true);
        GoalSelector.AddGoal(5, new LookAtPlayerGoal(this, typeof(Player), Watch), true);
        GoalSelector.AddGoal(6, new RandomLookAroundGoal(this), true);
        TargetSelector.AddGoal(1, HuntFor(typeof(Swet), prey => IsGuarding && prey is Swet { IsFriendly: false }),
            true);
        TargetSelector.AddGoal(2, HuntFor(typeof(AechorPlant), prey => IsGuarding), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttributes().RegisterAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(Strength);
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(1.0);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData group, string name)
    {
        Breed = MoaBreeds.Pick(Random);
        return base.FinalizeMobSpawn(difficulty, group, name);
    }

    public override void Tick()
    {
        base.Tick();
        SoftenFall();
        if (OnGround)
            Jumps = Breed.Jumps;
        if (_leapRest > 0 && --_leapRest == 0)
            EndLeap();
        if (Level.IsClientSide)
            TickLooks();
        else if (IsAlive())
            TickLife();
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!IsPlayerGrown)
            return base.MobInteract(player, hand);
        if (held.GetItem() == MoaBreeds.NatureStaff)
        {
            Command(player, held);
            return true;
        }
        if (!WantsFood(held))
            return base.MobInteract(player, hand);
        if (Level.IsClientSide)
            return true;
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        if (IsBaby())
            Feed();
        else
            Heal(MealHealing);
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder)
    {
        if (IsPlayerGrown && holder.ItemInstance.GetItem() == MoaBreeds.NatureStaff)
            return StringId.TooltipsSit;
        if (IsPlayerGrown && WantsFood(holder.ItemInstance))
            return IsBaby() ? StringId.TooltipsFeed : StringId.TooltipsHeal;
        return base.GetInteractTooltip(holder);
    }

    public override bool IsFood(ItemInstance stack) => false;

    public override bool CanMate(Animal partner) => false;

    public override AgableMob GetBreedOffspring(AgableMob partner) => null;

    public override bool IsSaddleable() => base.IsSaddleable() && IsPlayerGrown;

    public override bool RemoveWhenFarAway() => base.RemoveWhenFarAway() && !IsPlayerGrown;

    public override float GetSpeed() => RiddenSpeed;

    public override bool CanBeAffected(MobEffectInstance effectInstance) =>
        (!IsPlayerGrown || effectInstance.Effect != AetherEffects.Inebriation) &&
        base.CanBeAffected(effectInstance);

    public override void SetAge(int age)
    {
        if (age % GrowthStep == 0)
            base.SetAge(age);
    }

    public override void UpdateSize(bool baby)
    {
        float share = (baby ? Half : 1.0f) * (IsSitting ? Half : 1.0f);
        BaseWidth = Kind.Width / share;
        InternalSetSize(share);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_isSitting.Id)
            UpdateSize(IsBaby());
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutString(SavedBreed, Breed.Id);
        tag.PutInt(SavedJumps, Jumps);
        tag.PutBoolean(SavedHunger, IsHungry);
        tag.PutInt(SavedMeals, _meals);
        tag.PutBoolean(SavedGrown, IsPlayerGrown);
        tag.PutBoolean(SavedSitting, IsSitting);
        if (Followed != null)
            tag.PutString(SavedLeader, Followed);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        if (tag.GetBoolean(SavedYoung))
            SetBaby(true);
        Breed = MoaBreeds.Find(tag.GetString(SavedBreed), Random);
        Jumps = tag.GetInt(SavedJumps);
        IsHungry = tag.GetBoolean(SavedHunger);
        _meals = tag.GetInt(SavedMeals);
        IsPlayerGrown = tag.GetBoolean(SavedGrown);
        IsSitting = tag.GetBoolean(SavedSitting);
        Followed = tag.Contains(SavedLeader) ? tag.GetString(SavedLeader) : null;
    }

    protected override void OnLeap()
    {
        _leapRest = LeapRest;
        _flaps.Restart();
        if (OnGround || IsAfloat)
            return;
        --Jumps;
        if (Level.IsClientSide)
            Puffs.Surround(this, LeapPuffs);
    }

    private NearestAttackableTargetGoal HuntFor(System.Type prey, Func<Entity, bool> isPrey) =>
        new(this, prey, HuntOdds, false, false, new PreyFilter(isPrey), false, false);

    private bool WantsFood(ItemInstance stack) =>
        s_food.Contains(stack.GetItem()) && (IsBaby() ? IsHungry : GetHealth() < GetMaxHealth());

    private void Command(Player player, ItemInstance staff)
    {
        if (player.IsSneaking())
        {
            if (!Level.IsClientSide)
                Followed = Followed == null ? player.GetUUID() : null;
            return;
        }
        if (Level.IsClientSide)
        {
            Puffs.Surround(this, LeapPuffs);
            return;
        }
        staff.HurtAndBreak(1, player);
        IsSitting = !IsSitting;
    }

    private void Feed()
    {
        ++_meals;
        SetAge(Math.Min(_meals - Meals, 0) * GrowthStep);
        IsHungry = false;
    }

    private void TickLooks()
    {
        Wings.Tick(IsGrounded);
        if (IsHungry && Random.NextInt(AngerOdds) == 0)
            Level.AddParticle(ParticleType.ParticleAngryVillager, X + (Random.NextDouble() - Half) * BbWidth, Y + 1.0,
                Z + (Random.NextDouble() - Half) * BbWidth, 0.0, 0.0, 0.0, System.Array.Empty<int>());
    }

    private void TickLife()
    {
        if (Random.NextInt(HealingOdds) == 0)
            Heal(1.0f);
        if (!IsBaby())
        {
            IsHungry = false;
            _meals = 0;
            if (GetPassengers().Count == 0)
                _eggs.Tick(this);
        }
        else if (!IsHungry && Random.NextInt(HungerOdds) == 0)
            IsHungry = true;
        _flaps.Tick(this, AetherAnimals.Flap, !OnGround && !IsAfloat);
    }
}
