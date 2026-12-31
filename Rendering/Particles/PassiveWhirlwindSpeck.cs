using ArcAether.Mobs.Monsters.Whirlwinds;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Particles;

internal sealed class PassiveWhirlwindSpeck : WhirlwindSpeck
{
    private const float MostSize = 5.0f;
    private const float Life = 16.0f;
    private const float FullShade = 255.0f;
    private const int Mask = 0xFF;

    internal PassiveWhirlwindSpeck(Level level, double x, double y, double z, double xa, double ya, double za,
        Whirlwind source) : base(level, x, y, z, xa, ya, za, source)
    {
        Size = Random.NextFloat() * Random.NextFloat() * MostSize;
        Lifetime = (int)(Life / (Random.NextFloat() * 0.8f + 0.2f)) + 2;
        int colour = source?.Colour ?? 0;
        Red = (colour >> 16 & Mask) / FullShade;
        Green = (colour >> 8 & Mask) / FullShade;
        Blue = (colour & Mask) / FullShade;
    }

    protected override double Drag => 0.9;
}
