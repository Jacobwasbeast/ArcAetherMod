using Arc.Api.ObjectBuilder;
using ArcAether.Building;
using ConsolesForever.Blocks;

namespace ArcAether.Clouds;

internal static class AetherClouds
{
    private const float Hardness = 0.3f;

    internal static AercloudBlock Cold { get; private set; }
    internal static AercloudBlock Blue { get; private set; }
    internal static AercloudBlock Golden { get; private set; }

    internal static void Register()
    {
        Cold = Add("cold_aercloud", new AercloudBlock("cold_aercloud", MaterialColor.Snow));
        Blue = Add("blue_aercloud", new BlueAercloudBlock());
        Golden = Add("golden_aercloud", new AercloudBlock("golden_aercloud", MaterialColor.ColorYellow));
    }

    private static AercloudBlock Add(string name, AercloudBlock block) =>
        BuildingBlocks.Add(name, block,
            ArcBlockSettings.Of(Material.Wool).Strength(Hardness).Sounds(SoundType.Cloth).NonOpaque(),
            AetherShelves.NaturalBlocks);
}
