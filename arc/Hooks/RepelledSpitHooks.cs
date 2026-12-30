using Arc;
using ArcAether.Accessories;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(LlamaSpit))]
public static class RepelledSpitHooks
{
    [WrapCall("Tick", "LlamaSpit::OnHit")]
    public static bool Hitting(LlamaSpit receiver, ref HitResult result, ref bool hasHit) =>
        !Repulsion.Repels(receiver, receiver.Owner, result);
}
