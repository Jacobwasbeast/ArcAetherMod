using ArcAether.Mobs.Monsters.Whirlwinds;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Particles;

internal sealed class EvilWhirlwindSpeck : WhirlwindSpeck
{
    private const float LightestShade = 0.3f;
    private const float Growth = 2.625f;
    private const float Life = 8.0f;
    private const float LifeGrowth = 3.5f;
    private const float OpeningSpeed = 32.0f;

    private readonly float _fullSize;

    internal EvilWhirlwindSpeck(Level level, double x, double y, double z, double xa, double ya, double za,
        Whirlwind source) : base(level, x, y, z, xa, ya, za, source)
    {
        float shade = Random.NextFloat() * LightestShade;
        Red = shade;
        Green = shade;
        Blue = shade;
        _fullSize = Size * Growth;
        Lifetime = (int)((int)(Life / (Random.NextFloat() * 0.8f + 0.2f)) * LifeGrowth);
    }

    protected override double Drag => 0.96;

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        Size = _fullSize * Mth.Clamp((Age + partialTicks) / Lifetime * OpeningSpeed, 0.0f, 1.0f);
        base.Render(buffer, camera, partialTicks, xa, ya, za, xa2, za2);
    }
}
