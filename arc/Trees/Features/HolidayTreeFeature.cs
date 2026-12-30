using System;
using ArcAether.Presents;
using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Trees.Features;

internal sealed class HolidayTreeFeature : AetherTreeFeature
{
    private const int December = 12;
    private const int January = 1;
    private const int TrunkHeight = 9;
    private const int CrownRows = 8;
    private const int DecoratedOdds = 5;
    private const int PresentOdds = 11;
    private const int YardRadius = 10;
    private const int YardTop = 9;
    private const int YardBottom = -4;
    private const int Headroom = 4;

    internal HolidayTreeFeature() : base(SkyrootWood.Log, AetherTrees.HolidayLeaves, false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin) =>
        DateTime.Now.Month is December or January && base.Place(level, random, origin);

    protected override int PickHeight(Random random) => TrunkHeight;

    protected override int GetClearance(int y) => y == 0 ? 0 : 1;

    protected override Block PickLeaves(Random random) =>
        random.NextInt(DecoratedOdds) == 0 ? AetherTrees.DecoratedHolidayLeaves : AetherTrees.HolidayLeaves;

    protected override void Grow(Level level, Random random, BlockPos origin, int height)
    {
        for (int y = 0; y < height; ++y)
            PlaceLog(level, origin.Above(y));
        for (int row = 0; row < CrownRows; ++row)
            PlaceRow(level, random, origin.Above(height - row), row);
        for (int x = -YardRadius; x <= YardRadius; ++x)
        for (int z = -YardRadius; z <= YardRadius; ++z)
        {
            BlockPos column = origin.Offset(x, 0, z);
            int distanceSquared = x * x + z * z;
            if (distanceSquared <= YardRadius * YardRadius && level.HasChunkAt(column))
                Decorate(level, random, column, MathF.Sqrt(distanceSquared) / (YardRadius * YardRadius));
        }
    }

    private void PlaceRow(Level level, Random random, BlockPos center, int row)
    {
        switch (row)
        {
            case 0:
                PlaceSquare(level, random, center, 0);
                break;
            case 1:
                PlaceSquare(level, random, center, 1);
                break;
            case 2:
                PlaceSquare(level, random, center, 1);
                PlaceCorners(level, random, center, 1);
                break;
            case 3:
                PlaceRing(level, random, center, 1, 1);
                break;
            case 4:
                PlaceSquare(level, random, center, 2);
                PlaceRing(level, random, center, 3, 0);
                PlaceCorners(level, random, center, 2);
                break;
            case 5:
                PlaceRing(level, random, center, 1, 2);
                break;
            case 6:
                PlaceSquare(level, random, center, 3);
                PlaceRing(level, random, center, 4, 0);
                break;
            default:
                PlaceRing(level, random, center, 2, 2);
                break;
        }
    }

    private void PlaceRing(Level level, Random random, BlockPos center, int distance, int radius)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            PlaceSquare(level, random, center.Relative(side, distance), radius);
    }

    private void PlaceCorners(Level level, Random random, BlockPos center, int distance)
    {
        for (int x = -distance; x <= distance; x += 2 * distance)
        for (int z = -distance; z <= distance; z += 2 * distance)
            PlaceLeaf(level, random, center.Offset(x, 0, z));
    }

    private void PlaceSquare(Level level, Random random, BlockPos center, int radius)
    {
        for (int x = -radius; x <= radius; ++x)
        for (int z = -radius; z <= radius; ++z)
        {
            if (radius == 0 || Math.Abs(x) != radius || Math.Abs(z) != radius)
                PlaceLeaf(level, random, center.Offset(x, 0, z));
        }
    }

    private void Decorate(Level level, Random random, BlockPos column, float distance)
    {
        for (int y = YardTop; y >= YardBottom; --y)
        {
            BlockPos ground = column.Above(y);
            if (!level.IsEmptyBlock(ground.Above()) || !level.IsEmptyBlock(ground.Above(Headroom)))
                continue;
            BlockState state = level.GetBlockState(ground);
            bool isLeaf = state.GetMaterial() == Material.Leaves;
            if (!isLeaf && !IsSoil(state.GetBlock()) || distance > random.NextFloat() / 2.0f * (1.0f - distance))
                continue;
            bool isPresent = !isLeaf && random.NextInt(PresentOdds) == 0;
            Set(level, ground.Above(), (isPresent ? AetherPresents.Block : GameBlocks.Snow).DefaultBlockState);
        }
    }
}
