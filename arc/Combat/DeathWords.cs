using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Network.Packets.Clientbound;
using ConsolesForever.Util.Text;

namespace ArcAether.Combat;

internal static class DeathWords
{
    private const string Root = "death.attack.aether.";
    private const string VictimMark = "%1$s";
    private const string FighterMark = "%2$s";

    internal static ClientboundChatPacket Compose(string name, LivingEntity victim, Entity fighter)
    {
        string text = L10N.GetJavaString(Root + name).Replace(VictimMark, NameOf(victim));
        return new ClientboundChatPacket(fighter == null ? text : text.Replace(FighterMark, NameOf(fighter)),
            ChatPacketMessage.Text, -1);
    }

    private static string NameOf(Entity fighter)
    {
        string name = fighter.GetNetworkName();
        return name.Length > 0 ? name : MinecraftApp.Instance.GetEntityName(fighter.GetType(), -1);
    }
}
