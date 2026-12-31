using Arc;
using ArcAether.Rendering.Bosses;
using ConsolesForever.Client.Gui.Scenes;

namespace ArcAether.Hooks;

[Mixin(typeof(HUDScene))]
public static class BossBarHooks
{
    [Inject("UpdateBossBars", At.Return)]
    public static void Updating(HUDScene self, ref CallbackInfo ci)
    {
        if (self.State.BossBars.Count > 0)
            BossBars.Withhold(self);
    }
}
