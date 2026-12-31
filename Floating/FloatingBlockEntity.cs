using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcAether.Floating;

public sealed class FloatingBlockEntity : FallingBlockEntity
{
    private const string NaturalTag = "Natural";
    private const float Lift = 0.04f;
    private const float Drag = 0.98f;
    private const int TopHeight = 256;
    private const int LeastTimeAbove = 100;
    private const int MostTime = 600;
    private const int DustChance = 8;
    private const double DustDepth = 0.05;
    private const float FastSquared = 1.0f;

    private static EntityDataAccessor<int> s_state;

    private bool _isNatural = true;

    public FloatingBlockEntity(Level level) : base(level)
    {
    }

    private FloatingBlockEntity(Level level, BlockPos pos, BlockState state, bool isNatural)
        : base(level, pos.X + 0.5, pos.Y, pos.Z + 0.5, state)
    {
        _isNatural = isNatural;
        ShareState();
    }

    internal static void DefineData()
    {
        ulong type = FloatingBlocks.Type.GetGameType();
        SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.BlockPos);
        s_state = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
    }

    internal static void Launch(Level level, BlockPos pos, BlockState state, bool isNatural)
    {
        level.RemoveBlock(pos);
        level.AddEntity(new FloatingBlockEntity(level, pos, state, isNatural));
    }

    public override ulong GetType() => FloatingBlocks.Type.GetGameType();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_state, Block.GetStateId(Blocks.Sand.DefaultBlockState));
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (Level.IsClientSide && accessor.Id == s_state.Id)
            BlockState = Block.StateById(EntityData.Get(s_state));
    }

    public override void Tick()
    {
        if (BlockState.GetMaterial() == Material.Air)
        {
            Remove();
            return;
        }

        Xo = X;
        Yo = Y;
        Zo = Z;
        ++Time;
        if (!IsNoGravity())
            Yd += Lift;
        if (Level.IsClientSide)
            ShowDust();
        Move(MoverType.Self, Xd, Yd, Zd, false);
        if (!Level.IsClientSide)
            CheckArrival();
        Xd *= Drag;
        Yd *= Drag;
        Zd *= Drag;
    }

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt("Time", Time);
        tag.PutBoolean(NaturalTag, _isNatural);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Time = tag.GetInt("Time");
        _isNatural = tag.GetBoolean(NaturalTag);
        ShareState();
    }

    private void ShareState() => EntityData.Set(s_state, Block.GetStateId(BlockState), true);

    private void CheckArrival()
    {
        var pos = new BlockPos(this);
        bool isWetted = IsWetted(ref pos);
        if (VerticalCollision && !OnGround || isWetted)
        {
            Arrive(pos, isWetted);
            return;
        }

        if ((Time <= LeastTimeAbove || pos.Y > 0 && pos.Y <= TopHeight) && Time <= MostTime)
            return;
        if (!_isNatural)
            Drop(BlockState, pos);
        Remove();
    }

    private bool IsWetted(ref BlockPos pos)
    {
        if (!ConcretePowderBlock.Family.Contains(BlockState.GetBlock()))
            return false;
        if (Level.GetBlockState(pos).GetMaterial() == Material.Water)
            return true;
        if (Xd * Xd + Yd * Yd + Zd * Zd <= FastSquared)
            return false;
        HitResult hit = Level.Clip(Vec3.NewTemp(Xo, Yo, Zo), Vec3.NewTemp(X, Y, Z), true);
        if (hit == null || Level.GetBlockState(hit.AsBlockPos).GetMaterial() != Material.Water)
            return false;
        pos = hit.AsBlockPos;
        return true;
    }

    private void Arrive(BlockPos pos, bool isWetted)
    {
        BlockState replaced = Level.GetBlockState(pos);
        if (replaced.GetBlock() == Blocks.MovingPiston)
            return;
        Remove();
        Block block = BlockState.GetBlock();
        bool isHeld = isWetted || !FloatingBlock.IsFree(Level.GetBlockState(pos.Above()));
        bool fits = FloatingBlock.IsFree(replaced) && isHeld && block.CanSurvive(Level, pos, BlockState);
        bool isBreakable = !replaced.GetBlock().IsIndestructible();
        if (!fits && !(_isNatural && isBreakable))
        {
            Drop(BlockState, pos);
            return;
        }

        if (!Level.SetBlock(pos, BlockState, (int)UpdateFlag.All, false))
        {
            if (!_isNatural)
                Drop(BlockState, pos);
            return;
        }

        if (_isNatural && replaced.GetMaterial() != Material.Air)
            Drop(replaced, pos);
        (block as FallingBlock)?.OnLand(Level, pos, BlockState, replaced);
    }

    private void Drop(BlockState state, BlockPos pos)
    {
        if (DropItem && Level.GetGameRules().GetBoolean((int)GameRulesRule.Doentitydrops))
            state.GetBlock().SpawnResources(Level, pos, state, 0);
    }

    private void ShowDust()
    {
        if (Random.NextInt(DustChance) != 0)
            return;
        Level.AddParticle(ParticleType.ParticleFallingDust, X - 0.5 + Random.NextDouble(), Y - DustDepth,
            Z - 0.5 + Random.NextDouble(), 0.0, 0.0, 0.0, new[] { Block.GetStateId(BlockState) });
    }
}
