using Arc;
using ArcAether.Weapons;
using ConsolesForever.Entities;

namespace ArcAether.Hooks;

[Mixin(typeof(LightningBolt))]
public static class LightningHooks
{
    [WrapCall("Tick", "Entity::ThunderHit")]
    public static bool Striking(Entity receiver, ref LightningBolt lightningBolt) =>
        !GentleLightning.Spares(lightningBolt, receiver);
}
