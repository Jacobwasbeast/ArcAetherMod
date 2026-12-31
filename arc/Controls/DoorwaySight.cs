using Arc.Api.Client.Event.Lifecycle;
using ArcAether.Dungeons;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcAether.Controls;

internal static class DoorwaySight
{
    internal static void Register() => ClientTickEvents.EndClientTick.Register(Tick);

    private static void Tick(Minecraft client)
    {
        bool isBuilding = false;
        foreach (LocalPlayer player in client.LocalPlayers)
            isBuilding |= player != null && player.Abilities.Instabuild;
        DoorwayBlock.AreOpenOnesTouchable = isBuilding;
    }
}
