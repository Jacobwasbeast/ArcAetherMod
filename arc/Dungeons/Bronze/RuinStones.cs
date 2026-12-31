using ArcAether.Building;
using ArcAether.Terrain.Features;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Bronze;

internal static class RuinStones
{
    private const int BlockVariety = 4;
    private const int EdgeVariety = 3;

    internal static BlockState Pick(RuinShape shape, Random random)
    {
        bool isPlain = random.NextInt(shape == RuinShape.Block ? BlockVariety : EdgeVariety) != 0;
        if (shape == RuinShape.Block || random.NextBoolean())
            return NaturalState.Of(isPlain ? AetherMasonry.Holystone : AetherMasonry.MossyHolystone);
        StoneFamily family = isPlain ? AetherMasonry.HolystoneFamily : AetherMasonry.MossyHolystoneFamily;
        return family.Slab.DefaultBlockState.SetValue(HalfSlabBlock.Type,
            shape == RuinShape.Top ? HalfSlabBlock.Bottom : HalfSlabBlock.Top);
    }
}
