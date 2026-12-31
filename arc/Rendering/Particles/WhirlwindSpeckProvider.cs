using ArcAether.Mobs.Monsters.Whirlwinds;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Particles;

internal sealed class WhirlwindSpeckProvider : ParticleProvider
{
    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        Whirlwind source = @params.Length > 0 ? level.GetEntity(@params[0]) as Whirlwind : null;
        return source is EvilWhirlwind
            ? new EvilWhirlwindSpeck(level, x, y, z, xa, ya, za, source)
            : new PassiveWhirlwindSpeck(level, x, y, z, xa, ya, za, source);
    }
}
