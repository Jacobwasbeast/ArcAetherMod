using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Brain;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;

namespace ArcAether.Dungeons;

public sealed class TreasureChestBlock : ChestBlock
{
    private const float LooseResistance = 3.0f;
    private const float ResistanceScale = 5.0f;

    internal TreasureChestBlock() : base(ChestBlockType.Single)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        var chest = new TreasureChestBlockEntity();
        chest.SetLevel(level);
        return chest;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction clicked, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (itemInstance.HasCustomHoverName() && level.GetBlockEntity(pos) is TreasureChestBlockEntity chest)
            chest.SetCustomName(itemInstance.GetHoverNameUnfiltered(), itemInstance.GetOwnerUUID(),
                itemInstance.WasCreatedByRestrictedPlayer(), itemInstance.WasCreatedOnHost());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not TreasureChestBlockEntity chest)
            return true;
        if (chest.IsSealed)
            TryKey(chest, player, hand);
        if (chest.IsSealed)
            return true;
        player.OpenContainer(chest);
        PiglinAi.AngerNearbyPiglins(player, true);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is TreasureChestBlockEntity chest)
        {
            Containers.DropContents(level, pos, chest);
            level.UpdateNeighbourForOutputSignal(pos, this);
        }

        level.RemoveBlockEntity(pos);
    }

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) =>
        AbstractContainerMenu.GetRedstoneSignalFromBlockEntity(level.GetBlockEntity(pos));

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos) =>
        IsSealed(level, pos) ? 0.0f : base.GetDestroyProgress(state, player, level, pos);

    public override float GetExplosionResistance(BlockState state, LevelSource levelSource, BlockPos pos,
        Entity entity)
    {
        return IsSealed(levelSource, pos)
            ? base.GetExplosionResistance(state, levelSource, pos, entity)
            : LooseResistance / ResistanceScale;
    }

    private static bool IsSealed(LevelSource level, BlockPos pos) =>
        level.GetBlockEntity(pos) is TreasureChestBlockEntity { IsSealed: true };

    private static void TryKey(TreasureChestBlockEntity chest, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || held.GetItem() != chest.Kind.Key)
        {
            player.DisplayClientMessage(chest.Kind.LockedNote, true);
            return;
        }

        chest.Unseal();
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
    }
}
