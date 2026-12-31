using Arc;
using ArcAether.Accessories;
using ArcCurios;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Brain;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(PiglinAi))]
public static class GoldGloveHooks
{
    [Inject("IsWearingGold", At.Return)]
    public static void Judging(LivingEntity entity, ref CallbackInfo ci, ref bool result) =>
        result |= entity is Player player &&
            Curios.Of(player).Get(CurioSlots.Hands).GetItem() is GlovesItem { IsGold: true };
}
