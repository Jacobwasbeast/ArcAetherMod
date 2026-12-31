using ArcAether.Effects;
using ArcAether.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcAether.Darts;

public sealed class Dart : Arrow
{
    private const string AirTag = "TicksInAir";
    private const int MostAirTicks = 500;
    private const float Width = 0.5f;
    private const float ShieldWear = 3.0f;

    private static EntityDataAccessor<int> s_shooter;

    private readonly DartKind _kind;
    private int _airTicks;

    internal Dart(Level level, DartKind kind) : base(level)
    {
        _kind = kind;
        Prepare();
    }

    internal Dart(Level level, DartKind kind, LivingEntity owner) : base(level, owner)
    {
        _kind = kind;
        Prepare();
        EntityData.Set(s_shooter, owner.Id, true);
    }

    internal static void DefineData(DartKind kind) =>
        s_shooter = SynchedEntityData.DefineId(kind.Type.GetGameType(), EntityType.Arrow, EntityDataSerializers.Int);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_shooter, 0);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (Level.IsClientSide && accessor.Id == s_shooter.Id)
            Owner = Level.GetEntity(EntityData.Get(s_shooter));
    }

    public override ulong GetType() => _kind.Type.GetGameType();

    public override ItemInstance GetPickupItem() => new(_kind.Item);

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide && !InGround && ++_airTicks > MostAirTicks)
            Remove();
        if (IsInWater() || IsInLava())
            SetNoGravity(false);
    }

    public override bool OnHit(HitResult result)
    {
        bool isDone = base.OnHit(result);
        SetNoGravity(false);
        SetSoundEvent(AetherSounds.DartHit);
        if (!Level.IsClientSide && result.Entity is Player player && player.IsBlocking())
            player.HurtCurrentlyUsedShield(ShieldWear);
        return isDone;
    }

    public override void DoPostHurtEffects(LivingEntity entity)
    {
        base.DoPostHurtEffects(entity);
        if (Level.IsClientSide)
            return;
        entity.SetArrowCount(entity.GetArrowCount() - 1);
        if (entity is Player player)
            _kind.Stuck.Add(player);
        if (_kind.PoisonTicks > 0)
            entity.AddEffect(new MobEffectInstance(AetherEffects.Inebriation, _kind.PoisonTicks, 0), Owner);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(AirTag, _airTicks);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _airTicks = tag.GetInt(AirTag);
    }

    private void Prepare()
    {
        FjDerivedCtorCalls();
        SetSize(Width, Width);
        SetBaseDamage(_kind.Damage);
        SetSoundEvent(AetherSounds.DartHit);
    }
}
