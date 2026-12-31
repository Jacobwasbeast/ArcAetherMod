using System;
using ArcAether.Dungeons.Layout;
using ArcAether.Ground;
using ArcAether.Trees.Features;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Gold;

internal sealed class GoldenGrove : DungeonPiece
{
    private const float LowestShare = 0.75f;
    private const float TreeChance = 0.66f;

    private static readonly GoldenOakTreeFeature s_tree = new(false);

    private readonly int _odds;
    private readonly bool _hasFlowers;

    internal GoldenGrove(BoundingBox box, int odds, bool hasFlowers) : base(box)
    {
        _odds = odds;
        _hasFlowers = hasFlowers;
    }

    internal override void Build(Level level, BoundingBox clip, Random random)
    {
        for (int x = Math.Max(clip.X0, Box.X0); x <= Math.Min(clip.X1, Box.X1); ++x)
        for (int z = Math.Max(clip.Z0, Box.Z0); z <= Math.Min(clip.Z1, Box.Z1); ++z)
            if (random.NextInt(_odds) == 0 && FindGround(level, x, z) is { } pos && level.IsEmptyBlock(pos))
                Grow(level, random, pos);
    }

    private void Grow(Level level, Random random, BlockPos pos)
    {
        if (!_hasFlowers || random.NextFloat() < TreeChance)
        {
            s_tree.Place(level, random, pos);
            return;
        }

        Block flower = random.NextBoolean() ? Blocks.Dandelion : Blocks.Poppy;
        level.SetBlock(pos, flower.DefaultBlockState, Block.UpdateClients, false);
    }

    private BlockPos? FindGround(Level level, int x, int z)
    {
        int lowest = Box.Y0 + Mth.Floor((Box.Y1 - Box.Y0) * LowestShare);
        for (int y = Box.Y1; y > lowest; --y)
        {
            var pos = new BlockPos(x, y, z);
            if (AetherGround.IsSoil(level.GetBlockState(pos).GetBlock()))
                return pos.Above();
        }

        return null;
    }
}
