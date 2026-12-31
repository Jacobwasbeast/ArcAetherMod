using Arc.Api.Networking;
using Arc.Api.Util;
using ArcAether.Feats;
using ConsolesForever.Server.Players;

namespace ArcAether.Lore;

internal static class LoreReading
{
    internal static Identifier Channel { get; } = AetherRegistry.Id("lore_exists");

    internal static void Register() => ServerPlayNetworking.RegisterGlobalReceiver(Channel,
        (_, player, _, _, _) => Note(player));

    private static void Note(ServerPlayer player)
    {
        if (player.ContainerMenu is not LoreMenu menu || menu.Subject.IsEmpty())
            return;
        AetherFeats.LoreRead.Give(player);
        if (menu.Subject.GetItem() == BookOfLore.Item)
            AetherFeats.BookInBook.Give(player);
    }
}
