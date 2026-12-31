using Arc;
using ArcAether.Time;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(Level))]
public static class DayTimeHooks
{
    [Inject("ForceDayTime", At.Return)]
    public static void Force(Level self, long value, ref CallbackInfo ci)
    {
        if (self is not ServerLevel level || AetherClocks.Find(level) is not { } clock)
            return;
        clock.SetDayTime(value);
        AetherClocks.Share(level, clock);
    }
}
