using System;
using ArcAether.Buckets;
using ArcAether.Darts;
using ArcAether.Effects;
using ArcAether.Ground;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters;

public sealed class AechorPlant : DaylightMonster, IRangedAttackMob
{
    private const string SavedSize = "Size";
    private const string SavedPoison = "Poison Remaining";
    private const double Health = 15.0;
    private const int LargestSize = 4;
    private const int Doses = 2;
    private const int ShotWait = 60;
    private const float ShotRange = 10.0f;
    private const double Sight = 8.0;
    private const float ShotVolume = 2.0f;
    private const int SpawnOdds = 10;
    private const int HurtSpecks = 8;
    private const float SeedlingWidth = 0.75f;
    private const float WidthPerSize = 0.125f;
    private const float SeedlingHeight = 0.5f;
    private const float HeightPerSize = 0.075f;
    private const float EyeShare = 1.15f;
    private const float CalmSway = 0.15f;
    private const float AlertSway = 0.3f;
    private const float HurtSway = 0.45f;

    private static EntityDataAccessor<int> s_size;
    private static EntityDataAccessor<int> s_doses;
    private static EntityDataAccessor<bool> s_isAlert;

    private float _sway;
    private float _swayStep;

    public AechorPlant(Level level) : base(level)
    {
        if (level.IsClientSide)
            _sway = Random.NextFloat() * MathF.Tau;
    }

    internal override MobKind Kind => AetherMonsters.AechorPlant;

    internal int Size
    {
        get => EntityData.Get(s_size);
        private set
        {
            EntityData.Set(s_size, value, true);
            FitSize();
        }
    }

    internal bool IsAlert
    {
        get => EntityData.Get(s_isAlert);
        private set => EntityData.Set(s_isAlert, value, true);
    }

    private int DosesLeft
    {
        get => EntityData.Get(s_doses);
        set => EntityData.Set(s_doses, value, true);
    }

    internal static void DefineData(ulong type)
    {
        s_size = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
        s_doses = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Int);
        s_isAlert = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
    }

    internal float GetSway(float partialTicks) => _sway + _swayStep * partialTicks;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_size, 0);
        EntityData.Define(s_doses, Doses);
        EntityData.Define(s_isAlert, false);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_size.Id)
            FitSize();
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new RangedAttackGoal(this, this, 1.0, ShotWait, ShotRange), true);
        TargetSelector.AddGoal(1, new HurtByTargetGoal(this, false, System.Array.Empty<ulong>()), true);
        TargetSelector.AddGoal(2, new NearestAttackableTargetGoal(this, typeof(Player), true, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(0.0);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(1.0);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData group, string name)
    {
        Size = 1 + Random.NextInt(LargestSize);
        var pos = new BlockPos(this);
        SetPos(pos.X + 0.5, pos.Y, pos.Z + 0.5);
        return base.FinalizeMobSpawn(difficulty, group, name);
    }

    public override bool CheckSpawnRules()
    {
        var pos = new BlockPos(this);
        return Random.NextInt(SpawnOdds) == 0 && IsRooted(pos) && base.CheckSpawnRules() &&
               AetherMonsters.Surface.HasRoom(Level) && !FlowerWards.IsWarded(Level, pos);
    }

    public override int GetMaxSpawnClusterSize() => 1;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
        {
            if (HurtTime > 0 && HurtTime == HurtDuration)
                Burst();
            return;
        }

        if (!IsPassenger() && !IsRooted(new BlockPos(this)))
            Kill();
        if (IsAlert != (GetTarget() != null))
            IsAlert = !IsAlert;
    }

    public override void AiStep()
    {
        base.AiStep();
        if (!Level.IsClientSide)
            return;
        _sway += _swayStep;
        _swayStep = HurtTime > 0 ? HurtSway : IsAlert ? AlertSway : CalmSway;
        if (_sway >= MathF.Tau)
            _sway -= MathF.Tau;
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (DosesLeft <= 0 || !SkyrootBuckets.IsHolding(held, BucketFillType.Empty))
            return base.MobInteract(player, hand);
        if (!Level.IsClientSide)
            --DosesLeft;
        player.SetItemInHand(hand,
            ((SkyrootBucketItem)held.GetItem()).CreateResultItem(held, player, SkyrootBuckets.Poison, null));
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        DosesLeft > 0 && SkyrootBuckets.IsHolding(holder.ItemInstance, BucketFillType.Empty)
            ? StringId.TooltipsCollect
            : base.GetInteractTooltip(holder);

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        double x = target.X - X;
        double z = target.Z - Z;
        double distance = Math.Sqrt(x * x + z * z + 0.1);
        double lift = 0.1 + distance * 0.5 + (Y - target.Y) * 0.25;
        double share = 1.5 / distance;
        var needle = new Dart(Level, DartKind.Needle, this);
        needle.Shoot(x * share, lift + 0.5, z * share, 0.285f + (float)lift * 0.08f, 1.0f);
        PlaySound(AetherMonsters.AechorPlantShoot, ShotVolume, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        Level.AddEntity(needle);
    }

    public override bool CanSee(Entity entity) => DistanceToSqr(entity) <= Sight * Sight && base.CanSee(entity);

    public override void Push(double x, double y, double z)
    {
    }

    public override void JumpFromGround()
    {
    }

    public override bool CanBeLeashed(Player player) => false;

    public override float GetEyeHeight() => BbHeight / EyeShare;

    public override bool CanBeAffected(MobEffectInstance effectInstance) =>
        effectInstance.Effect != AetherEffects.Inebriation && base.CanBeAffected(effectInstance);

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(SavedSize, Size);
        tag.PutInt(SavedPoison, DosesLeft);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        if (tag.Contains(SavedSize))
            Size = tag.GetInt(SavedSize);
        if (tag.Contains(SavedPoison))
            DosesLeft = tag.GetInt(SavedPoison);
    }

    private bool IsRooted(BlockPos pos) => Level.GetBlock(pos.Below()) == AetherGround.Grass;

    private void FitSize() => SetSize(SeedlingWidth + Size * WidthPerSize, SeedlingHeight + Size * HeightPerSize);

    private void Burst()
    {
        for (int i = 0; i < HurtSpecks; ++i)
            Level.AddParticle(ParticleType.ParticlePortal, X + Stray(), Y + 0.25 + Stray(), Z + Stray(), Stray(), 0.25,
                Stray(), System.Array.Empty<int>());
    }

    private double Stray() => (Random.NextFloat() - Random.NextFloat()) * 0.5;
}
