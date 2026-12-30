using System;
using ArcAether.Building;
using ArcAether.Ground;
using ArcAether.Trees.Features;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Terrain.Features;

internal sealed class CrystalIslandFeature : Feature
{
    private const int Radius = 2;
    private const int Depth = 3;

    private readonly CrystalTreeFeature _tree = new();

    internal CrystalIslandFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (!_tree.Place(level, random, origin.Above()))
            return false;
        BlockState grass = NaturalState.Of(AetherGround.Grass);
        BlockState stone = NaturalState.Of(AetherMasonry.Holystone);
        for (int depth = 0; depth < Depth; ++depth)
        {
            int reach = depth == Depth - 1 ? 1 : Radius;
            for (int x = -reach; x <= reach; ++x)
            for (int z = -reach; z <= reach; ++z)
            {
                if (Math.Abs(x) + Math.Abs(z) <= reach)
                    SetBlock(level, origin.Offset(x, -depth, z), depth == 0 ? grass : stone, Block.UpdateClients);
            }
        }

        return true;
    }
}
