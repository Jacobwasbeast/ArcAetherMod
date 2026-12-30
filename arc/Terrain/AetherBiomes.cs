using Arc.Api.Biomes;

namespace ArcAether.Terrain;

internal static class AetherBiomes
{
    private const float Temperature = 0.8f;
    private const uint SkyColour = 0xC0C0FF;
    private const uint FogColour = 0x9393BC;

    private static readonly AetherBiome[] s_biomes = new AetherBiome[(int)SkyBiome.Forest + 1];

    internal static AetherBiome Get(SkyBiome kind) => s_biomes[(int)kind];

    internal static void Register()
    {
        Add("skyroot_meadow", SkyBiome.Meadow);
        Add("skyroot_grove", SkyBiome.Grove);
        Add("skyroot_woodland", SkyBiome.Woodland);
        Add("skyroot_forest", SkyBiome.Forest);
    }

    private static void Add(string name, SkyBiome kind) => s_biomes[(int)kind] = ArcBiomes.Register(
        AetherRegistry.Id(name), (number, properties) =>
        {
            properties.SetTemperatureAndDownfall(Temperature, 0.0f);
            properties.Dry();
            return new AetherBiome(number, properties) { SkyColor = SkyColour, FogColor = FogColour };
        });
}
