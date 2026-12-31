using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Whirlwinds;

public sealed class EvilWhirlwind : Whirlwind
{
    private const int SpecksPerTick = 3;
    private const int LifeShare = 2;

    public EvilWhirlwind(Level level) : base(level)
    {
    }

    internal override MobKind Kind => AetherMonsters.EvilWhirlwind;

    internal override bool StopsAtTarget => true;

    protected override int Specks => SpecksPerTick;

    protected override ParticleType Speck => AetherMonsters.EvilWhirlwindSpeck;

    protected override ResourceLocation Junk => AetherMonsters.EvilWhirlwindJunk;

    protected override int NewLifetime() => base.NewLifetime() / LifeShare;
}
