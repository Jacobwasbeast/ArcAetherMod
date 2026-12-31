using ConsolesForever.Entities;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal interface IValkyrie
{
    ValkyrieFlight Flight { get; }

    bool AppearNear(Entity target);
}
