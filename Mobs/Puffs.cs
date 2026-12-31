using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs;

internal static class Puffs
{
    internal const byte EventId = 70;

    private const double Drift = 0.02;
    private const double Lead = 10.0;
    private const double Scatter = 0.375;

    internal static void At(Level level, BlockPos pos)
    {
        Random random = level.Random;
        level.SendParticles(ParticleType.ParticleExplode, pos.X + 0.5 + Stray(random), pos.Y + 0.5 + Stray(random),
            pos.Z + 0.5 + Stray(random), 1, 0.0, 0.0, 0.0, 0.0, System.Array.Empty<int>());
    }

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

    private static double Stray(Random random) => (random.NextFloat() - random.NextFloat()) * Scatter;
}
