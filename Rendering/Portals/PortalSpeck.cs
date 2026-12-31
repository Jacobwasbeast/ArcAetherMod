using ConsolesForever.Client.Particles;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Portals;

internal sealed class PortalSpeck : NetherPortalParticle
{
    private const float LeastShade = 0.4f;
    private const float ShadeSpread = 0.6f;
    private const float WarmShare = 0.2f;

    internal PortalSpeck(Level level, double x, double y, double z, double xa, double ya, double za) : base(level, x,
        y, z, xa, ya, za)
    {
        float shade = Random.NextFloat() * ShadeSpread + LeastShade;
        Red = shade * WarmShare;
        Green = shade * WarmShare;
        Blue = shade;
    }
}
