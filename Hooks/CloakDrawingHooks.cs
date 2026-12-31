using Arc;
using ArcAether.Accessories;
using ArcAether.Rendering.Accessories;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(PlayerRenderer))]
public static class CloakDrawingHooks
{
    [Inject("Render", At.Head)]
    public static void Drawing(PlayerRenderer self, Entity entity, double x, double y, double z, float yaw,
        float partialTick, ref CallbackInfo ci)
    {
        if (InvisibilityCloak.Hides((Player)entity))
            ci.Cancel();
    }

    [Inject("RenderRightHand", At.Head)]
    public static void HidingRight(PlayerRenderer self, Player player, ref CallbackInfo ci) => Hide(player, ref ci);

    [Inject("RenderLeftHand", At.Head)]
    public static void HidingLeft(PlayerRenderer self, Player player, ref CallbackInfo ci) => Hide(player, ref ci);

    [Inject("RenderRightHand", At.Return)]
    public static void DressingRight(PlayerRenderer self, Player player, ref CallbackInfo ci) =>
        WornHand.Draw(self, player, true);

    [Inject("RenderLeftHand", At.Return)]
    public static void DressingLeft(PlayerRenderer self, Player player, ref CallbackInfo ci) =>
        WornHand.Draw(self, player, false);

    private static void Hide(Player player, ref CallbackInfo ci)
    {
        if (InvisibilityCloak.Hides(player))
            ci.Cancel();
    }
}
