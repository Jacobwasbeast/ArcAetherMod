using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcAether.Mobs.Animals;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcAether.Controls;

internal static class AerbunnyHop
{
    internal static void Register() => ClientTickEvents.EndClientTick.Register(Tick);

    private static void Tick(Minecraft client)
    {
        foreach (LocalPlayer player in client.LocalPlayers)
        {
            if (player != null && AerbunnyKeeper.Find(player) is { } aerbunny && aerbunny.TryLift(player))
                ClientPlayNetworking.Send(player.PacketListener, AerbunnyKeeper.PuffChannel, PacketByteBufs.Create());
        }
    }
}
