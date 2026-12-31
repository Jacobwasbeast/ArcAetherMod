using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Server.Players;

namespace ArcAether.Mobs.Monsters.Bosses;

internal static class QueenTalks
{
    internal static Identifier OpenChannel { get; } = AetherRegistry.Id("queen_dialogue");

    internal static Identifier AnswerChannel { get; } = AetherRegistry.Id("npc_player_interact");

    internal static void Register() => ServerPlayNetworking.RegisterGlobalReceiver(AnswerChannel,
        (_, player, _, buffer, _) => Answer(player, buffer.ReadVarInt(), buffer.ReadVarInt()));

    internal static void Open(ServerPlayer visitor, ValkyrieQueen queen, string title) =>
        ServerPlayNetworking.Send(visitor, OpenChannel,
            PacketByteBufs.Create().WriteVarInt(queen.Id).WriteString(title));

    private static void Answer(ServerPlayer player, int id, int request)
    {
        if (player.Level.GetEntity(id) is ValkyrieQueen queen && queen.Visitor == player)
            queen.Answer(player, (QueenRequest)request);
    }
}
