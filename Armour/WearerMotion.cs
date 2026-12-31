using System;
using Arc.Api.Attachments;
using ConsolesForever.Entities;

namespace ArcAether.Armour;

internal sealed class WearerMotion
{
    private const float DepthGain = 0.1f;

    private static AttachmentType<WearerMotion> s_motion;

    private int _lastTick;

    internal float Depth { get; private set; }

    internal int FlightTicks { get; set; }

    internal float FlightSpeed { get; set; } = 1.0f;

    internal static void Register() =>
        s_motion = AttachmentRegistry.Create<WearerMotion>(AetherRegistry.Id("wearer_motion")).Register();

    internal static WearerMotion Of(LivingEntity wearer)
    {
        if (!wearer.Attachments().Has(s_motion))
            wearer.Attachments().Set(s_motion, new WearerMotion());
        WearerMotion motion = wearer.Attachments().Get(s_motion);
        if (wearer.TickCount - motion._lastTick is < 0 or > 1)
            motion.Depth = 0.0f;
        motion._lastTick = wearer.TickCount;
        return motion;
    }

    internal float Deepen() => Depth = Math.Min(Depth + DepthGain, 1.0f);
}
