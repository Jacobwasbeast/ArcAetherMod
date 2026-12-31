using ArcAether.Mobs.Monsters.Dungeons;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcAether.Dungeons;

public sealed class ChestMimicBlock : BaseEntityBlock
{
    private const float Volume = 0.5f;
    private const float Range = 16.0f;

    private static readonly DirectionProperty s_facing = HorizontalDirectionalBlock.FacingProperty;
    private static readonly AABB s_shape = AABB.NewPermanent(1.0 / 16.0, 0.0, 1.0 / 16.0, 15.0 / 16.0, 14.0 / 16.0,
        15.0 / 16.0);

    internal ChestMimicBlock() : base(Material.Wood)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(s_facing, Direction.North));
    }

    internal BlockState Face(Direction direction) => DefaultBlockState.SetValue(s_facing, direction);

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        var chest = new ChestMimicBlockEntity();
        chest.SetLevel(level);
        return chest;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool HasCustomBreakingProgress(BlockState state) => true;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Entity;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsOpen;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction clicked, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        Face(placer.GetDirection().GetOpposite());

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!level.IsClientSide && !ChestBlock.IsChestBlockedAt(level, pos))
            Wake(level, pos, state);
        return true;
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (!level.IsClientSide)
            Wake(level, pos, state);
    }

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(s_facing, Direction.From2DDataValue(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(s_facing).Data2D;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(s_facing, rotation.Rotate(state.GetValue(s_facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        Rotate(state, mirror.GetRotation(state.GetValue(s_facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { s_facing }, 1);

    private static void Wake(Level level, BlockPos pos, BlockState state)
    {
        var mimic = (Mimic)DungeonSpawns.Place(DungeonMonsters.Mimic, level, pos,
            state.GetValue(s_facing).ToYRot());
        level.RemoveBlock(pos);
        level.PlaySound(null, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, AetherDungeons.MimicOpen, SoundSource.Blocks,
            Volume, level.Random.NextFloat() * 0.1f + 0.9f, Range);
        mimic.Puff();
    }
}
