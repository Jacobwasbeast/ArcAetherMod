using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Moas;

public sealed class MoaEggItem : Item
{
    private const float FullTurn = 360.0f;

    private readonly MoaBreed _breed;

    internal MoaEggItem(MoaBreed breed) => _breed = breed;

    internal int Shell => _breed.Shell;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!player.Abilities.Instabuild)
            return InteractionResult.Fail;
        if (level.IsClientSide || simulate)
            return InteractionResult.Success;
        ItemInstance egg = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(pos.Relative(direction), direction, egg))
            return InteractionResult.Fail;
        BlockState state = level.GetBlockState(pos);
        if (level.GetBlockEntity(pos) is MobSpawnerBlockEntity spawner)
        {
            Fill(spawner);
            level.SendBlockUpdated(pos, state, state, (int)UpdateFlag.All, true);
        }
        else
            Hatch(level, state.GetBlock().Material.BlocksMotion() ? pos.Relative(direction) : pos, egg);
        return InteractionResult.Success;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance egg = player.GetItemInHand(hand);
        if (!player.Abilities.Instabuild)
            return new InteractionResultHolder(InteractionResult.Fail, egg);
        HitResult hit = GetPlayerPOVHitResult(level, player, true);
        if (hit is not { Type: HitResultType.Block } ||
            !level.GetBlockState(hit.AsBlockPos).GetBlock().Instanceof(BlockType.Liquid))
            return new InteractionResultHolder(InteractionResult.Pass, egg);
        BlockPos pos = hit.AsBlockPos;
        if (!level.MayInteract(player, pos, null) || !player.MayUseItemAt(pos, hit.Direction, egg))
            return new InteractionResultHolder(InteractionResult.Fail, egg);
        if (!level.IsClientSide)
            Hatch(level, pos, egg);
        return new InteractionResultHolder(InteractionResult.Success, egg);
    }

    private void Fill(MobSpawnerBlockEntity spawner)
    {
        spawner.Spawner.SetEntityId(AetherRegistry.Id("moa").ToResourceLocation());
        CompoundTag moa = spawner.Spawner.NextSpawnData.Tag;
        moa.PutString(Moa.SavedBreed, _breed.Id);
        moa.PutBoolean(Moa.SavedGrown, true);
        spawner.SetChanged();
    }

    private void Hatch(Level level, BlockPos pos, ItemInstance egg)
    {
        var moa = new Moa(level);
        moa.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, level.Random.NextFloat() * FullTurn, 0.0f);
        moa.FinalizeMobSpawn(level.GetCurrentDifficultyAt(pos), null, "");
        moa.Breed = _breed;
        moa.IsPlayerGrown = true;
        if (egg.HasCustomHoverName())
            moa.SetCustomName(egg.GetHoverNameUnfiltered(), egg.GetOwnerUUID(), egg.WasCreatedByRestrictedPlayer());
        level.AddEntity(moa);
        moa.PlayAmbientSound();
    }
}
