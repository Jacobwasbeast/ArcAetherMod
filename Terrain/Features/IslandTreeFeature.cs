using ArcAether.Trees.Features;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain.Features;

internal sealed class IslandTreeFeature : Feature
{
    private const float GoldenChance = 0.01f;

    private readonly SkyrootTreeFeature _skyroot = new(false);
    private readonly GoldenOakTreeFeature _goldenOak = new(false);

    internal IslandTreeFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin) => random.NextFloat() < GoldenChance
        ? _goldenOak.Place(level, random, origin)
        : _skyroot.Place(level, random, origin);
}
