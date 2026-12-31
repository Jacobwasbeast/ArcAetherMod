using Arc;
using ArcAether.Feats;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;

namespace ArcAether.Hooks;

[Mixin(typeof(PressStartToPlayComponent))]
public static class FeatChimeHooks
{
    [Inject("ShowToast", At.Return)]
    public static void Ring(PressStartToPlayComponent self, PressStartToPlayToast toast, ref CallbackInfo ci)
    {
        if (FeatChimes.Find(toast.Achievement) is { } chime)
            Minecraft.GetInstance().SoundEngine.PlayUI(chime, 1.0f, 1.0f);
    }
}
