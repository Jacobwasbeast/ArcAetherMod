using Arc;
using ArcAether.Rendering.Sky;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcAether.Hooks;

[Mixin(typeof(SkyRenderer))]
public static class AetherSunlightHooks
{
    [WrapCall("RenderSky", "Textures::BindTexture")]
    public static bool Binding(Textures receiver, ref ResourceLocation location)
    {
        AetherSunlight.Fade(location);
        return true;
    }
}
