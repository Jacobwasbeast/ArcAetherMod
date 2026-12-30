using System;
using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Trees.Features;

internal sealed class CrystalTreeFeature : AetherTreeFeature
{
    private const int TrunkHeight = 7;
    private const int FruitOdds = 5;

    private static readonly int[] s_branches = { 2, 5 };
    private static readonly int[] s_crown = { 0, 1, 2, 1, 2, 2 };
    private static readonly bool[] s_isRagged = { false, false, true, false, true, false };

    internal CrystalTreeFeature() : base(SkyrootWood.Log, AetherTrees.CrystalLeaves, false)
    {
    }

    protected override bool NeedsSoil => false;

    protected override int PickHeight(Random random) => TrunkHeight;

    protected override int GetClearance(int y) => y == 0 ? 0 : 1;

    protected override Block PickLeaves(Random random) =>
        random.NextInt(FruitOdds) == 0 ? AetherTrees.CrystalFruitLeaves : AetherTrees.CrystalLeaves;

    protected override void Grow(Level level, Random random, BlockPos origin, int height)
    {
        for (int y = 0; y < height; ++y)
            PlaceLog(level, origin.Above(y));
        foreach (int branch in s_branches)
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            PlaceLog(level, origin.Above(branch).Relative(side));
        for (int row = 0; row < s_crown.Length; ++row)
            PlaceRow(level, random, origin.Above(height - row), s_crown[row], s_isRagged[row]);
    }

    private void PlaceRow(Level level, Random random, BlockPos center, int radius, bool isRagged)
    {
        for (int x = -radius; x <= radius; ++x)
        for (int z = -radius; z <= radius; ++z)
        {
            int distance = Math.Abs(x) + Math.Abs(z);
            if (isRagged ? distance <= radius : distance < 2 * radius || radius == 0)
                PlaceLeaf(level, random, center.Offset(x, 0, z));
        }
    }
}
