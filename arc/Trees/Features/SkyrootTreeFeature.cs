using System;
using ArcAether.Woods;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Trees.Features;

internal sealed class SkyrootTreeFeature : AetherTreeFeature
{
    private const int ShortestTrunk = 4;
    private const int TrunkHeights = 3;
    private const int LeafRows = 4;

    internal SkyrootTreeFeature(bool notifies) : base(SkyrootWood.Log, AetherTrees.SkyrootLeaves, notifies)
    {
    }

    protected override int PickHeight(Random random) => ShortestTrunk + random.NextInt(TrunkHeights);

    protected override int GetClearance(int y) => y == 0 ? 0 : 1;

    protected override void Grow(Level level, Random random, BlockPos origin, int height)
    {
        for (int y = 0; y < height; ++y)
            PlaceLog(level, origin.Above(y));
        for (int row = 0; row < LeafRows; ++row)
            PlaceRow(level, random, origin.Above(height - row), row);
    }

    private void PlaceRow(Level level, Random random, BlockPos center, int row)
    {
        int radius = 1 + row / 2;
        for (int x = -radius; x <= radius; ++x)
        for (int z = -radius; z <= radius; ++z)
        {
            bool isCorner = Math.Abs(x) == radius && Math.Abs(z) == radius;
            if (!isCorner || random.NextInt(2) != 0 && row != 0)
                PlaceLeaf(level, random, center.Offset(x, 0, z));
        }
    }
}
