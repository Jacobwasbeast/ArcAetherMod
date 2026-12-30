using System;
using Arc;
using ArcAether.Rendering.LifeShards;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;

namespace ArcAether.Hooks;

[Mixin(typeof(HudStatusBars))]
public static class ArmourRowHooks
{
    [WrapCall("Draw", "HudStatusBars::DrawArmour")]
    public static bool Raising(HudStatusBars bars, ref MenuPainter painter, ref HudState state, ref float left,
        ref float top, ref uint colour)
    {
        if (SilverHearts.AreShown(state))
            top -= SilverHearts.RowHeight;
        return true;
    }

    [Inject("Draw", At.Return)]
    public static void Stacking(HudStatusBars self, MenuPainter painter, HudState state, float width, float top,
        uint colour, ref CallbackInfo ci, ref float result)
    {
        if (SilverHearts.AreShown(state))
            result = Math.Min(result, SilverHearts.FindTop(state, top));
    }
}
