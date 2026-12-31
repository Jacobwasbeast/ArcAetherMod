using Arc;
using ArcAether.Terrain;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(Level))]
public static class AetherWeatherHooks
{
    private const float SkyRain = 0.26f;
    private const float SkyThunder = 0.18f;
    private const float CloudRain = 0.58f;
    private const float CloudThunder = 0.46f;

    [ModifyValue("GetSkyColor", "Level::GetRainLevel")]
    public static float RainingInSky(float level, Level self) => Soften(self, level, SkyRain);

    [ModifyValue("GetSkyColor", "Level::GetThunderLevel")]
    public static float ThunderingInSky(float level, Level self) => Soften(self, level, SkyThunder);

    [ModifyValue("GetCloudColor", "Level::GetRainLevel")]
    public static float RainingOnClouds(float level, Level self) => Soften(self, level, CloudRain);

    [ModifyValue("GetCloudColor", "Level::GetThunderLevel")]
    public static float ThunderingOnClouds(float level, Level self) => Soften(self, level, CloudThunder);

    private static float Soften(Level level, float strength, float share) =>
        level.Dimension is AetherDimension ? strength * share : strength;
}
