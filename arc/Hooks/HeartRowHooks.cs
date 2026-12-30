using Arc;
using ArcAether.Rendering.LifeShards;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;

namespace ArcAether.Hooks;

[Mixin(typeof(HudPainter))]
public static class HeartRowHooks
{
    [Inject("DrawStatus", At.Return)]
    public static void Drawing(HudPainter self, MenuPainter painter, HudState state, float width, float top,
        uint colour, ref CallbackInfo ci)
    {
        if (SilverHearts.AreShown(state))
            SilverHearts.Draw(self, painter, state, width, top, colour);
    }
}
