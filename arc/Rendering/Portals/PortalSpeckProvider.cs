using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Portals;

internal sealed class PortalSpeckProvider : ParticleProvider
{
    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => new PortalSpeck(level, x, y, z, xa, ya, za);
}
