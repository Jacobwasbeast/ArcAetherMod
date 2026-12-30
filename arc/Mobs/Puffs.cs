using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs;

internal static class Puffs
{
    private const double Drift = 0.02;
    private const double Lead = 10.0;

    internal static void Surround(Entity entity, int count)
    {
        Random random = entity.Random;
        for (int i = 0; i < count; i++)
        {
            double xd = random.NextGaussian() * Drift;
            double yd = random.NextGaussian() * Drift;
            double zd = random.NextGaussian() * Drift;
            entity.Level.AddParticle(ParticleType.ParticleExplode,
                entity.X + (random.NextFloat() * 2.0f - 1.0f) * entity.BbWidth - xd * Lead,
                entity.Y + random.NextFloat() * entity.BbHeight - yd * Lead,
                entity.Z + (random.NextFloat() * 2.0f - 1.0f) * entity.BbWidth - zd * Lead, xd, yd, zd,
                System.Array.Empty<int>());
        }
    }
}
