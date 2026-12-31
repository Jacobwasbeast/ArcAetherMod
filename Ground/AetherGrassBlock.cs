using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Ground;

public class AetherGrassBlock : GrassBlock
{
    private const int LivingLight = 4;
    private const int SpreadingLight = 9;
    private const int ClearLight = 2;
    private const int SpreadTries = 4;
    private const int BonemealTries = 128;
    private const int TriesPerStep = 16;
    private const int FlowerOdds = 8;
    private const int RegrowthOdds = 10;

    private readonly bool _spreads;

    internal AetherGrassBlock(MaterialColor color, bool spreads)
    {
        _spreads = spreads;
        MaterialColor = color;
        RegisterDefaultState(StateDefinition.Any().SetValue(Snowy, false).SetValue(DoubleDrops.Property, false));
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide)
            return;
        BlockPos above = pos.Above();
        if (level.GetRawBrightness(above) < LivingLight && GetCover(level, above) > ClearLight)
            level.SetBlockAndUpdate(pos, AetherGround.Dirt.DefaultBlockState);
        else if (_spreads && level.GetRawBrightness(above) >= SpreadingLight)
            Spread(level, pos, random);
    }

    public override bool ShouldBlockTick(Level level, BlockPos pos, BlockState state) =>
        _spreads ? base.ShouldBlockTick(level, pos, state) : level.GetRawBrightness(pos.Above()) < LivingLight;

    public override void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        for (int i = 0; i < BonemealTries; ++i)
        {
            BlockPos target = pos.Above();
            if (!Wander(level, random, ref target, i / TriesPerStep))
                continue;
            BlockState found = level.GetBlockState(target);
            if (found.GetBlock() == AetherGround.Grass && random.NextInt(RegrowthOdds) == 0)
                AetherGround.Grass.PerformBonemeal(level, random, target, found);
            if (found.GetBlock().Material == Material.Air)
                Plant(level, random, target);
        }
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) =>
        AetherGround.Dirt.GetResource(AetherGround.Dirt.DefaultBlockState, random, lootBonus);

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(DoubleDrops.Property, DoubleDrops.FromBit(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => DoubleDrops.ToBit(state);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Snowy, DoubleDrops.Property }, 2);

    private static int GetCover(Level level, BlockPos pos) =>
        Math.Max(level.GetBlockState(pos).GetLightBlock(), level.GetExtraBlockState(pos).GetLightBlock());

    private static void Spread(Level level, BlockPos pos, Random random)
    {
        for (int i = 0; i < SpreadTries; ++i)
        {
            BlockPos target = pos.Offset(random.NextInt(3) - 1, random.NextInt(5) - 3, random.NextInt(3) - 1);
            if (target.Y < 0 || !level.HasChunkAt(target) || level.GetBlock(target) != AetherGround.Dirt)
                continue;
            BlockPos above = target.Above();
            if (level.GetRawBrightness(above) >= LivingLight && GetCover(level, above) <= ClearLight &&
                !level.GetBlockState(above).GetMaterial().IsLiquid())
                level.SetBlockAndUpdate(target, AetherGround.Grass.DefaultBlockState);
        }
    }

    private static void Plant(Level level, Random random, BlockPos pos)
    {
        Block block = random.NextInt(FlowerOdds) == 0
            ? level.GetBiome(pos).GetRandomFlower(random, pos).Block
            : GameBlocks.Grass;
        if (block.CanSurvive(level, pos, block.DefaultBlockState))
            level.SetBlock(pos, block.DefaultBlockState, UpdateAll, false);
    }

    private bool Wander(Level level, Random random, ref BlockPos pos, int steps)
    {
        for (int i = 0; i < steps; ++i)
        {
            pos = pos.Offset(random.NextInt(3) - 1, (random.NextInt(3) - 1) * random.NextInt(3) / 2,
                random.NextInt(3) - 1);
            if (level.GetBlock(pos.Below()) != this || level.GetBlockState(pos).IsSolidBlockingCube())
                return false;
        }

        return true;
    }
}
