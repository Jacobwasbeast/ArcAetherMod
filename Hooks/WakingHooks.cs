using Arc;
using ArcAether.Time;
using ConsolesForever.GameRules;
using ConsolesForever.Server.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(ServerLevel))]
public static class WakingHooks
{
    [Inject("AwakenAllPlayers", At.Head)]
    public static void Wake(ServerLevel self, ref CallbackInfo ci)
    {
        if (AetherClocks.Find(self) is not { } clock ||
            !self.GetGameRules().GetBoolean((int)GameRulesRule.Daylight))
            return;
        clock.SkipToMorning();
        AetherClocks.Share(self, clock);
    }
}
