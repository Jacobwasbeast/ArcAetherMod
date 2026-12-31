using System.Collections.Generic;
using ArcAether.Mobs;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons;

public sealed class DoorwayBlock : Block
{
    private static readonly AABB s_marker = new(0.3125, 0.3125, 0.3125, 0.6875, 0.6875, 0.6875);
    private static readonly AABB s_full = new(0.0, 0.0, 0.0, 1.0, 1.0, 1.0);

    private readonly MobKind _boss;

    internal DoorwayBlock(Block stone, MobKind boss) : base(stone.Material)
    {
        _boss = boss;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Invisible, false));
    }

    internal static AbstractProperty<bool> Invisible { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("invisible");

    internal static bool AreOpenOnesTouchable { get; set; }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction face, float hitX, float hitY, float hitZ, bool soundOnly)
    {
        if (!player.Abilities.Instabuild)
            return false;
        if (!soundOnly)
            level.SetBlock(pos, Turn(state, !state.GetValue(Invisible)), UpdateAll, false);
        return true;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) =>
        state.GetValue(Invisible) ? s_marker : s_full;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) =>
        state.GetValue(Invisible) ? null : s_full;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (!state.GetValue(Invisible) || _boss != null && entity?.GetType() == _boss.GameType)
            AddCollisionAABB(pos, entityBox, collidingBoxes, s_full);
    }

    public override bool MayPick(BlockState state, bool includeLiquid) =>
        AreOpenOnesTouchable || !state.GetValue(Invisible);

    public override BlockRenderShape GetRenderShape(BlockState state) =>
        state.GetValue(Invisible) ? BlockRenderShape.Invisible : BlockRenderShape.Model;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetBlockState(int data) => Turn(DefaultBlockState, data != 0);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Invisible) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Invisible }, 1);

    internal static BlockState Turn(BlockState state, bool isInvisible) => state.SetValue(Invisible, isInvisible);
}
