using Arc.Api.Client.Event.Lifecycle;
using ArcAether.Time;

namespace ArcAether.Controls;

internal static class AetherClockHands
{
    internal static void Register() => ClientTickEvents.EndWorldTick.Register(AetherClocks.Follow);
}
