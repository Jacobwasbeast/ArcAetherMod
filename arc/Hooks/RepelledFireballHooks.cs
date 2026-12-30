using Arc;
using ArcAether.Accessories;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(Fireball))]
public static class RepelledFireballHooks
{
    [WrapCall("Tick", "Fireball::OnHit")]
    public static bool Hitting(Fireball receiver, ref HitResult result) =>
        !Repulsion.Repels(receiver, receiver.Owner, result);
}
