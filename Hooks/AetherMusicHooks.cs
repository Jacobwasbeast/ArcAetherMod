using Arc;
using ArcAether.Sounds;
using ConsolesForever.Client.Audio;

namespace ArcAether.Hooks;

[Mixin(typeof(SoundEngine))]
public static class AetherMusicHooks
{
    [Inject("GetMusicEvent", At.Return)]
    public static void Choosing(SoundEngine self, ref CallbackInfo ci, ref string result) =>
        result = AetherMusic.Choose(result);

    [Inject("IsNetherEvent", At.Return)]
    public static void Interrupting(string @event, ref CallbackInfo ci, ref bool result) =>
        result |= AetherMusic.Interrupts(@event);

    [Inject("UpdateMusic", At.Head)]
    public static void Updating(SoundEngine self, ref CallbackInfo ci) => AetherMusic.HurryBossTheme(self);
}
