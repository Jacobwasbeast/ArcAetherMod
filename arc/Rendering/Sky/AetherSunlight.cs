using System;
using ArcAether.Terrain;
using ArcAether.Time;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Sky;

internal static class AetherSunlight
{
    private const int SunsetStart = 38400;
    private const int SunriseStart = 71400;
    private const float FadePerTick = 0.00167f;

    internal static void Fade(ResourceLocation body)
    {
        Level level = Minecraft.GetInstance().Level;
        if (level?.Dimension is not AetherDimension dimension)
            return;
        float sun = GetSunOpacity(dimension.Clock.TimeOfDay);
        float opacity;
        if (body.GetTexture() == (int)TextureName.TerrainSun)
            opacity = sun;
        else if (body.GetTexture() == (int)TextureName.TerrainMoonPhases)
            opacity = 1.0f - sun;
        else
            return;
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, Math.Max(opacity - level.GetRainLevel(1.0f), 0.0f));
    }

    private static float GetSunOpacity(int time)
    {
        if (time > SunriseStart)
            return Math.Min((time - SunriseStart) * FadePerTick, 1.0f);
        return time > SunsetStart ? Math.Max(1.0f - (time - SunsetStart) * FadePerTick, 0.0f) : 1.0f;
    }
}
