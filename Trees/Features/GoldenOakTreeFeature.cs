using ArcAether.Woods;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Trees.Features;

internal sealed class GoldenOakTreeFeature : AetherTreeFeature
{
    private const int TrunkHeight = 10;
    private const int LowestBranch = 5;
    private const int HighestBranch = 8;
    private const int BranchOdds = 3;
    private const int CrownTop = 1;
    private const int CrownBottom = -6;
    private const int CrownRadius = 4;
    private const int CrownCenter = 2;
    private const int CrownSize = 12;
    private const int CrownRoughness = 5;

    internal GoldenOakTreeFeature(bool notifies) : base(SkyrootWood.GoldenOakLog, AetherTrees.GoldenOakLeaves,
        notifies)
    {
    }

    protected override int PickHeight(Random random) => TrunkHeight;

    protected override int GetClearance(int y) => 0;

    protected override void Grow(Level level, Random random, BlockPos origin, int height)
    {
        for (int y = 0; y < height; ++y)
        {
            if (y is >= LowestBranch and <= HighestBranch && random.NextInt(BranchOdds) > 0)
                PlaceBranch(level, random, origin.Above(y), y / 4 - 1);
            PlaceLog(level, origin.Above(y));
        }

        PlaceCrown(level, random, origin.Above(height));
    }

    private void PlaceBranch(Level level, Random random, BlockPos pos, int slant)
    {
        int x = random.NextInt(3) - 1;
        int z = random.NextInt(3) - 1;
        for (int i = 0; i < random.NextInt(2) + 1; ++i)
        {
            pos = pos.Offset(x, slant, z);
            PlaceLog(level, pos);
        }
    }

    private void PlaceCrown(Level level, Random random, BlockPos center)
    {
        for (int y = CrownTop; y >= CrownBottom; --y)
        for (int x = -CrownRadius; x <= CrownRadius; ++x)
        for (int z = -CrownRadius; z <= CrownRadius; ++z)
        {
            int rise = y + CrownCenter;
            if (x * x + rise * rise + z * z <= CrownSize + random.NextInt(CrownRoughness))
                PlaceLeaf(level, random, center.Offset(x, y, z));
        }
    }
}
