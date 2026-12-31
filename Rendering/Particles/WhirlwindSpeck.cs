using System;
using ArcAether.Mobs.Monsters.Whirlwinds;
using ConsolesForever.Client.Particles;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Particles;

internal abstract class WhirlwindSpeck : Particle
{
    private const int Frames = 8;
    private const double Lift = 0.115;
    private const double Buoyancy = 0.004;
    private const double Orbit = 0.25;
    private const double OrbitLead = 160.0 * Math.PI / 180.0;
    private const double GroundDrag = 0.7;

    protected WhirlwindSpeck(Level level, double x, double y, double z, double xa, double ya, double za,
        Whirlwind source) : base(level, x, y, z, xa, ya, za)
    {
        Source = source;
        if (source == null)
            return;
        SetPos(source.X, source.Y, source.Z);
        Xo = X;
        Yo = Y;
        Zo = Z;
    }

    protected Whirlwind Source { get; }

    protected abstract double Drag { get; }

    public override ulong GetType() => ParticleKind.Explode;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        if (Age++ >= Lifetime)
            Remove();
        SetMiscTex(Frames - 1 - Age * Frames / Math.Max(Lifetime, 1));
        if (Source is { Removed: false })
            Circle();
        Yd += Buoyancy;
        Move(Xd, Yd, Zd);
        Xd *= Drag;
        Yd *= Drag;
        Zd *= Drag;
        if (!OnGround)
            return;
        Xd *= GroundDrag;
        Zd *= GroundDrag;
    }

    private void Circle()
    {
        double x = Source.X - X;
        double y = Source.Y - Y;
        double z = Source.Z - Z;
        double speed = Math.Sqrt(x * x + y * y + z * z) * Orbit;
        double angle = Math.Atan2(x, z) + OrbitLead;
        Xd = -Math.Cos(angle) * speed;
        Yd = Lift;
        Zd = Math.Sin(angle) * speed;
    }
}
