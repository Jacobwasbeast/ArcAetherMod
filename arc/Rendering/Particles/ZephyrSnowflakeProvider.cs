using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Particles;

internal sealed class ZephyrSnowflakeProvider : ParticleProvider
{
    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => new ZephyrSnowflake(level, x, y, z, xa, ya, za);
}
