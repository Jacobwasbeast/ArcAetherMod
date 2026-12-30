using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Trees;

public class AetherLeafBlock : LeafBlock
{
    private const int PersistentBit = 4;
    private const int CheckBit = 8;

    internal AetherLeafBlock(MaterialColor color) : base(PlanksBlockVariant.Oak)
    {
        ByWood[PlanksBlockVariant.Oak.Data] = GameBlocks.OakLeaves;
        MaterialColor = color;
        RegisterDefaultState(DefaultBlockState.SetValue(CheckDecay, false).SetValue(DoubleDrops.Property, false));
    }

    private static bool IsFancy => GameBlocks.OakLeaves.IgnoreSimilarity;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || !ShouldBlockTick(level, pos, state) || !level.HasChunksAt(pos, LeafSupport.Reach))
            return;
        if (LeafSupport.IsHeld(level, pos))
            level.SetBlock(pos, state.SetValue(CheckDecay, false), UpdateInvisible, false);
        else
            Die(level, pos);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) => DefaultBlockState.SetValue(Decayable, false);

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(Decayable, (data & PersistentBit) == 0)
            .SetValue(CheckDecay, (data & CheckBit) != 0)
            .SetValue(DoubleDrops.Property, DoubleDrops.FromBit(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) =>
        base.ConvertBlockStateToLegacyData(state) | DoubleDrops.ToBit(state);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { CheckDecay, Decayable, DoubleDrops.Property }, 3);

    public override MaterialColor GetMapColor(BlockState state, LevelSource levelSource, BlockPos pos) =>
        MaterialColor;

    public override bool IsSolidRender(BlockState state) => !IsFancy;

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos,
        Direction direction)
    {
        if (!IsFancy && levelSource.GetBlockState(pos.Relative(direction)).GetBlock() is LeafBlock)
            return false;
        return BlockShouldRenderFace(state, levelSource, pos, direction);
    }
}
