using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Swets;

public sealed class GoldenSwet : Swet
{
    public GoldenSwet(Level level) : base(level)
    {
    }

    internal override MobKind Kind => AetherMonsters.GoldenSwet;
}
