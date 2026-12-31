using Arc.Api.Tags;
using ArcAether.Dungeons.Layout;
using ArcAether.Plants;
using ArcAether.Terrain.Decoration;
using ArcAether.Terrain.Features;
using ArcAether.Terrain;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using System.Collections.Generic;
using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Bronze;

internal sealed class SurfaceRuins : DungeonPiece
{
    private const int LowestTop = -2;
    private const int SoilDepth = -4;
    private const int FlowerTries = 24;

    private static readonly Tag<Block> s_ground = TagRegistry.Block(AetherRegistry.Id("aether_island_blocks"));
    private static readonly PlantPatchFeature s_whiteFlowers = new(AetherPlants.WhiteFlower, FlowerTries / 2);
    private static readonly PlantPatchFeature s_purpleFlowers = new(AetherPlants.PurpleFlower, FlowerTries / 2);

    private readonly IslandColumns _ground;

    internal SurfaceRuins(IslandColumns ground, BoundingBox box) : base(box) => _ground = ground;

    internal override void Build(Level level, BoundingBox clip, Random random)
    {
        for (int x = Box.X0; x <= Box.X1; ++x)
        {
            AddColumn(level, clip, random, x, Box.Z0);
            AddColumn(level, clip, random, x, Box.Z1);
        }

        for (int z = Box.Z0 + 1; z < Box.Z1; ++z)
        {
            AddColumn(level, clip, random, Box.X0, z);
            AddColumn(level, clip, random, Box.X1, z);
        }

        BlockPos center = Box.GetCenter();
        if (!clip.IsInside(center))
            return;
        BlockPos surface = IslandSurface.FindTop(level, center.X, center.Z);
        s_whiteFlowers.Place(level, random, surface);
        s_purpleFlowers.Place(level, random, surface);
    }

    private void AddColumn(Level level, BoundingBox clip, Random random, int x, int z)
    {
        if (!clip.IsInside(new BlockPos(x, Box.Y0, z)))
            return;
        bool isCut = (x + z & 1) == 1 || random.NextBoolean();
        int cut = isCut ? random.NextInt(4) + random.NextInt(4) + 1 : 0;
        int height = Math.Max(random.NextInt(2) - random.NextInt(2) - cut, LowestTop);
        int surface = _ground.Get(x, z).FindTop();
        FillGaps(level, random, FindGaps(level, random, height, new BlockPos(x, surface, z)));
        Set(level, new BlockPos(x, surface + height, z), height < 1 ? RuinShape.Block : RuinShape.Top, random);
    }

    private List<BlockPos> FindGaps(Level level, Random random, int height, BlockPos surface)
    {
        int shift = (int)Math.Floor(random.NextFloat() * height + 0.5f);
        var gaps = new List<BlockPos>();
        for (int y = Box.Y0 - surface.Y; y < height; ++y)
        {
            BlockPos pos = surface.Above(y);
            BlockState state = level.GetBlockState(pos);
            if (y >= SoilDepth || (IsGround(state) || state.GetMaterial() == Material.Air) &&
                IsGround(level.GetBlockState(pos.Below(shift))))
                gaps.Add(pos);
        }

        return gaps;
    }

    private static void FillGaps(Level level, Random random, List<BlockPos> gaps)
    {
        if (gaps.Count == 0)
            return;
        BlockPos last = gaps[0].Below();
        foreach (BlockPos pos in gaps)
        {
            bool isBroken = pos.Y - last.Y != 1;
            Set(level, pos, isBroken && level.IsEmptyBlock(pos) ? RuinShape.Bottom : RuinShape.Block, random);
            if (isBroken)
                Set(level, last.Above(), level.IsEmptyBlock(last.Above()) ? RuinShape.Top : RuinShape.Block, random);
            last = pos;
        }
    }

    private static void Set(Level level, BlockPos pos, RuinShape shape, Random random) =>
        level.SetBlock(pos, RuinStones.Pick(shape, random), Block.UpdateAll, false);

    private static bool IsGround(BlockState state) => s_ground.Contains(state.GetBlock());
}
