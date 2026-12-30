using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Plants;

public sealed class BerryBushStemBlock : BerryPlantBlock, IBonemealableBlock
{
    private const int LightNeeded = 9;
    private const int GrowthOdds = 60;
    private const float BonemealChance = 0.45f;

    private static readonly AABB s_stem = AABB.NewPermanent(0.125, 0.0, 0.125, 0.875, 0.8125, 0.875);

    internal BerryBushStemBlock() : base(s_stem)
    {
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        base.Tick(level, pos, state, random);
        if (!level.IsClientSide && level.GetBlock(pos) == this &&
            level.GetRawBrightness(pos.Above()) >= LightNeeded && random.NextInt(GrowthOdds) == 0)
            PerformBonemeal(level, random, pos, state);
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide) => true;

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state) =>
        random.NextFloat() <= BonemealChance;

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state) =>
        level.SetBlockAndUpdate(pos, AetherPlants.BerryBush.Matching(state));
}
