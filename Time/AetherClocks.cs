using Arc.Api.Attachments;
using Arc.Api.Event.Lifecycle;
using ArcAether.Terrain;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcAether.Time;

internal static class AetherClocks
{
    private const int ShareTicks = 20;
    private const string TimeTag = "DayTime";
    private const string EternalTag = "EternalDay";

    private static AttachmentType<ClockReading> s_reading;

    internal static void Register()
    {
        s_reading = AttachmentRegistry.Create<ClockReading>(AetherRegistry.Id("clock"))
            .Persistent((tag, reading) =>
            {
                tag.PutLong(TimeTag, reading.DayTime);
                tag.PutBoolean(EternalTag, reading.IsEternalDay);
            }, tag => new ClockReading(tag.GetLong(TimeTag), tag.GetBoolean(EternalTag)))
            .Synced((buffer, reading) => buffer.WriteLong(reading.DayTime).WriteBoolean(reading.IsEternalDay),
                buffer => new ClockReading(buffer.ReadLong(), buffer.ReadBoolean())).Register();
        ServerWorldEvents.Load.Register((_, level) => Restore(level));
        ServerTickEvents.EndWorldTick.Register(Tick);
        EternalDayCommand.Register();
    }

    internal static AetherClock Find(Level level) => (level.Dimension as AetherDimension)?.Clock;

    internal static void Follow(Level level)
    {
        if (Find(level) is not { } clock)
            return;
        AttachmentHolder shared = level.Attachments();
        if (shared.Has(s_reading) && shared.Get(s_reading) is var reading && reading != clock.Shared)
            clock.Adopt(reading);
        else
            Advance(level, clock);
    }

    internal static void Share(ServerLevel level, AetherClock clock)
    {
        if (clock.Reading == clock.Shared)
            return;
        clock.MarkShared();
        level.Attachments().Set(s_reading, clock.Shared);
    }

    private static void Restore(ServerLevel level)
    {
        if (Find(level) is { } clock && level.Attachments().Has(s_reading))
            clock.Adopt(level.Attachments().Get(s_reading));
    }

    private static void Tick(ServerLevel level)
    {
        if (Find(level) is not { } clock)
            return;
        Advance(level, clock);
        if (level.GetGameTime() % ShareTicks == 0)
            Share(level, clock);
    }

    private static void Advance(Level level, AetherClock clock)
    {
        if (level.GetGameRules().GetBoolean((int)GameRulesRule.Daylight))
            clock.Tick();
    }
}
