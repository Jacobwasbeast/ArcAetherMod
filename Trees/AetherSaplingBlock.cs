using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Trees;

public sealed class AetherSaplingBlock : Bush, IBonemealableBlock
{
    private const int LightNeeded = 9;
    private const int GrowthOdds = 7;
    private const float BonemealChance = 0.45f;

    private static readonly AABB s_shape = AABB.NewPermanent(0.1, 0.0, 0.1, 0.9, 0.8, 0.9);

    private readonly Feature _tree;

    internal AetherSaplingBlock(Feature tree)
    {
        _tree = tree;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Stage, 0));
    }

    private static IntegerProperty Stage { get; } = (IntegerProperty)IntegerProperty.Create("stage", 0, 1);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        base.Tick(level, pos, state, random);
        if (level.GetBlock(pos) == this && level.GetRawBrightness(pos.Above()) >= LightNeeded &&
            random.NextInt(GrowthOdds) == 0)
            PerformBonemeal(level, random, pos, state);
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide) => true;

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state) =>
        random.NextFloat() < BonemealChance;

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        if (state.GetValue(Stage) == 0)
        {
            level.SetBlock(pos, state.Cycle(Stage), UpdateInvisible, false);
            return;
        }

        level.SetBlock(pos, GameBlocks.Air.DefaultBlockState, UpdateInvisible, false);
        if (!_tree.Place(level, random, pos))
            level.SetBlock(pos, state, UpdateInvisible, false);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Stage, data & 1);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Stage);

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Stage }, 1);
}
