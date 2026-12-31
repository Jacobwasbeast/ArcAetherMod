using System;
using ConsolesForever.Client.Particles;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Particles;

internal sealed class ZephyrSnowflake : Particle
{
    private const int Frames = 8;
    private const double Drift = 0.05;
    private const double Fall = 0.009;
    private const double SideDrag = 0.95;
    private const double DropDrag = 0.9;
    private const float Life = 16.0f;

    internal ZephyrSnowflake(Level level, double x, double y, double z, double xa, double ya, double za) : base(level,
        x, y, z, xa, ya, za)
    {
        Xd = xa + (Random.NextFloat() * 2.0f - 1.0f) * Drift;
        Yd = ya + (Random.NextFloat() * 2.0f - 1.0f) * Drift;
        Zd = za + (Random.NextFloat() * 2.0f - 1.0f) * Drift;
        Size = Random.NextFloat() * Random.NextFloat() + 1.0f;
        Lifetime = (int)(Life / (Random.NextFloat() * 0.8f + 0.2f)) + 2;
        Red = 0.923f;
        Green = 0.964f;
        Blue = 0.999f;
        SetMiscTex(Frames - 1);
    }

    public override ulong GetType() => ParticleKind.SnowShovel;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        if (Age++ >= Lifetime)
            Remove();
        SetMiscTex(Math.Max(Frames - 1 - Age * Frames / Lifetime, 0));
        Yd -= Fall;
        Move(Xd, Yd, Zd);
        Xd *= SideDrag;
        Yd *= DropDrag;
        Zd *= SideDrag;
    }
}
