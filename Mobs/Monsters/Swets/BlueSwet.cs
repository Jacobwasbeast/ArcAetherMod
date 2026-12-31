using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Swets;

public sealed class BlueSwet : Swet
{
    public BlueSwet(Level level) : base(level)
    {
    }

    internal override MobKind Kind => AetherMonsters.BlueSwet;
}
