using Arc;
using ArcAether.Armour;
using ArcAether.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Entities;

namespace ArcAether.Hooks;

[Mixin(typeof(FogRenderer))]
public static class AetherFogHooks
{
    private const int InOpenAir = 1;
    private const float NearestFog = 0.5f;
    private const float RainShare = 0.2f;
    private const float ThunderShare = 0.3f;
    private const double NoVoid = 1.0;
    private const float LavaClarity = 0.2f;

    [ModifyValue("SetupClearColor", "Level::GetRainLevel")]
    public static float Raining(float level) => IsInAether() ? level * RainShare : level;

    [ModifyValue("SetupClearColor", "Level::GetThunderLevel")]
    public static float Thundering(float level) => IsInAether() ? level * ThunderShare : level;

    [ModifyValue("SetupClearColor", "Dimension::GetClearColorScale")]
    public static double DarkeningVoid(double scale) => IsInAether() ? NoVoid : scale;

    [ModifyConstant("SetupFog", 0.25f, Ordinal = InOpenAir)]
    public static float Starting(float share) => IsInAether() ? NearestFog : share;

    [ModifyConstant("SetupFog", 2.0f)]
    public static float ThickeningLava(float density, GameRenderer renderer, bool sky, float partialTick) =>
        renderer.GetCamera() is LivingEntity wearer && WornArmour.HasSet(wearer, ArmourMetal.Phoenix)
            ? density * LavaClarity
            : density;

    private static bool IsInAether() => Minecraft.GetInstance().Level is { } level && AetherWorld.IsAether(level);
}
