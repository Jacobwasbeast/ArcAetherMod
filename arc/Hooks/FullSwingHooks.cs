using Arc;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(Player))]
public static class FullSwingHooks
{
    private const float NeverSweeping = -1.0f;

    [Inject("Attack", At.Head)]
    public static void Swinging(Player self, Entity entity, ref CallbackInfo ci) => FullSwing.Begin(self);

    [Inject("Attack", At.Return)]
    public static void Swung(Player self, Entity entity, ref CallbackInfo ci) => FullSwing.End();

    [ModifyValue("Attack", "LivingEntity::GetSpeed")]
    public static float Sweeping(float speed, Player self) =>
        self.GetMainHandItem().GetItem() is AetherSwordItem { Sweeps: false } ? NeverSweeping : speed;
}
