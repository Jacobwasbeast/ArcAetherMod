using System;
using ArcAether.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Animals;

public sealed class Sheepuff : AetherAnimal, IShearable
{
    private const string SavedShorn = "Sheared";
    private const string SavedPuff = "Puffed";
    private const string SavedColour = "Color";
    private const double Health = 8.0;
    private const double WalkSpeed = 0.23;
    private const float Sight = 6.0f;
    private const int ColourBits = 15;
    private const int ShornBit = 16;
    private const int MealsToPuff = 2;
    private const int GrowthPerMeal = 60;
    private const int Float = 20;
    private const double MostFall = -0.05;
    private const double PuffedJump = 1.8;
    private const int ExtraWool = 3;
    private const float ShearRange = 16.0f;
    private const float Fling = 0.1f;
    private const float FlingUp = 0.05f;
    private const int HeadMoveTicks = 4;
    private const float GrazingPitch = MathF.PI / 5.0f;
    private const float ChewPitch = 0.21991149f;
    private const float ChewRate = 28.7f;

    private static readonly Bait s_bait = new("sheepuff");
    private static EntityDataAccessor<byte> s_wool;
    private static EntityDataAccessor<bool> s_isPuffed;

    private readonly PathNavigation _walking;
    private readonly PathNavigation _falling;
    private GrazeGoal _graze;
    private int _grazeTicks;
    private int _meals;

    public Sheepuff(Level level) : base(level)
    {
        MoveControl = new FallMoveControl(this);
        _walking = Navigation;
        _falling = new FallNavigation(this, level);
    }

    internal override MobKind Kind => AetherAnimals.Sheepuff;

    internal bool IsShorn => (EntityData.Get(s_wool) & ShornBit) != 0;
    internal bool IsPuffed => EntityData.Get(s_isPuffed);
    internal DyeColor Colour => DyeColor.FromBlockData(EntityData.Get(s_wool) & ColourBits);

    internal static void DefineData(ulong type)
    {
        s_wool = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Byte);
        s_isPuffed = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_wool, (byte)0);
        EntityData.Define(s_isPuffed, false);
    }

    public override void RegisterGoals()
    {
        _graze = new GrazeGoal(this);
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 1.25), true);
        GoalSelector.AddGoal(2, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new TemptGoal(this, 1.1, s_bait.Items, false), true);
        GoalSelector.AddGoal(4, new FollowParentGoal(this, 1.1), true);
        GoalSelector.AddGoal(5, _graze, true);
        GoalSelector.AddGoal(6, new FallStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(7, new LookAtPlayerGoal(this, typeof(Player), Sight), true);
        GoalSelector.AddGoal(8, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(WalkSpeed);
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData group, string name)
    {
        SetColour(Fleece.Pick(Level.Random));
        return base.FinalizeMobSpawn(difficulty, group, name);
    }

    public override void CustomServerAiStep()
    {
        _grazeTicks = _graze.TicksLeft;
        base.CustomServerAiStep();
    }

    public override void AiStep()
    {
        if (Level.IsClientSide)
            _grazeTicks = Math.Max(0, _grazeTicks - 1);
        base.AiStep();
    }

    public override void Tick()
    {
        base.Tick();
        Navigation = IsPuffed ? _falling : _walking;
        if (!IsPuffed)
            return;
        SoftenFall();
        Yd = Math.Max(Yd, MostFall);
    }

    public override void JumpFromGround()
    {
        base.JumpFromGround();
        if (IsPuffed)
            Yd += PuffedJump;
    }

    public override void Ate()
    {
        ++_meals;
        if (IsShorn)
        {
            SetShorn(false);
            _meals = 0;
        }
        else if (_meals >= MealsToPuff)
        {
            SetPuffed(true);
            _meals = 0;
        }

        if (IsBaby())
            AgeUp(GrowthPerMeal);
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() == Items.Shears && ReadyForShearing())
        {
            if (!Level.IsClientSide)
                Shear(SoundSource.Players);
            held.HurtAndBreak(1, player);
            return true;
        }

        return TryDye(player, held) || base.MobInteract(player, hand);
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder)
    {
        Item held = holder.ItemInstance.GetItem();
        if (held == Items.Shears && ReadyForShearing())
            return StringId.TooltipsShear;
        return DyeItem.GetColor(held) is { } dye && !IsShorn && Colour != dye
            ? StringId.TooltipsDye
            : base.GetInteractTooltip(holder);
    }

    public bool ReadyForShearing() => IsAlive() && !IsShorn && !IsBaby();

    public void Shear(SoundSource source)
    {
        Level.PlaySound(null, X, Y, Z, AetherAnimals.Shear, source, 1.0f, 1.0f, ShearRange);
        int count = (IsPuffed ? 2 : 1) + Random.NextInt(ExtraWool);
        _meals = 0;
        if (IsPuffed)
            SetPuffed(false);
        else
            SetShorn(true);
        for (int i = 0; i < count; ++i)
        {
            if (SpawnAtLocation(new ItemInstance(ColoredBlock.Wool.Get(Colour)), 1.0f) is not { } wool)
                continue;
            wool.Xd += (Random.NextFloat() - Random.NextFloat()) * Fling;
            wool.Yd += Random.NextFloat() * FlingUp;
            wool.Zd += (Random.NextFloat() - Random.NextFloat()) * Fling;
        }
    }

    public override ResourceLocation GetDefaultLootTable() => IsShorn ? Kind.Loot : Fleece.GetLoot(Colour);

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
        if (!IsPuffed)
            base.CauseFallDamage(fallDistance, damageMultiplier);
    }

    public override int GetMaxFallDistance() => !OnGround && IsPuffed ? Float : base.GetMaxFallDistance();

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner)
    {
        var lamb = new Sheepuff(Level);
        lamb.SetColour(Fleece.Blend(Level, Colour, ((Sheepuff)partner).Colour));
        return lamb;
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == (byte)EntityEvent.EatGrass)
            _grazeTicks = GrazeGoal.Length;
        else
            base.HandleEntityEvent(@event, data);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(SavedShorn, IsShorn);
        tag.PutBoolean(SavedPuff, IsPuffed);
        tag.PutByte(SavedColour, (byte)Colour.BlockData);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetShorn(tag.GetBoolean(SavedShorn));
        SetPuffed(tag.GetBoolean(SavedPuff));
        SetColour(DyeColor.FromBlockData(tag.GetByte(SavedColour)));
    }

    internal float GetHeadDrop(float partialTicks)
    {
        if (_grazeTicks <= 0)
            return 0.0f;
        if (_grazeTicks < HeadMoveTicks)
            return (_grazeTicks - partialTicks) / HeadMoveTicks;
        return Math.Min(1.0f, (GrazeGoal.Length - _grazeTicks + partialTicks) / HeadMoveTicks);
    }

    internal float GetHeadPitch(float partialTicks)
    {
        if (_grazeTicks <= 0)
            return XRot * Mth.DegToRad;
        if (_grazeTicks <= HeadMoveTicks || _grazeTicks > GrazeGoal.Length - HeadMoveTicks)
            return GrazingPitch;
        float chew = (_grazeTicks - HeadMoveTicks - partialTicks) / (GrazeGoal.Length - 2 * HeadMoveTicks);
        return GrazingPitch + ChewPitch * Mth.Sin(chew * ChewRate);
    }

    internal void SetPuffed(bool isPuffed) => EntityData.Set(s_isPuffed, isPuffed, true);

    private bool TryDye(Player player, ItemInstance held)
    {
        int cost = IsPuffed ? 2 : 1;
        if (DyeItem.GetColor(held.GetItem()) is not { } dye || IsShorn || Colour == dye || held.GetCount() < cost)
            return false;
        if (Level.IsClientSide)
            return true;
        SetColour(dye);
        if (!player.Abilities.Instabuild)
            held.Shrink(cost);
        return true;
    }

    private void SetShorn(bool isShorn)
    {
        int wool = EntityData.Get(s_wool);
        EntityData.Set(s_wool, (byte)(isShorn ? wool | ShornBit : wool & ~ShornBit), true);
    }

    private void SetColour(DyeColor colour) =>
        EntityData.Set(s_wool, (byte)((EntityData.Get(s_wool) & ~ColourBits) | colour.BlockData), true);
}
