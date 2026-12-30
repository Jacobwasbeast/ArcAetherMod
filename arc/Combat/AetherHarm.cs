using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;
using ConsolesForever.Util.Text;

namespace ArcAether.Combat;

internal sealed class AetherHarm : DamageSource
{
    private const string VictimMark = "%1$s";
    private const string FighterMark = "%2$s";

    private readonly string _key;

    private AetherHarm(string name) : base(ChatPacketMessage.DeathGeneric, ChatPacketMessage.DeathGeneric) =>
        _key = "death.attack.aether." + name;

    internal static DamageSource Inebriation { get; } = new AetherHarm("inebriation").BypassArmor();

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity victim)
    {
        LivingEntity fighter = victim.GetKillCredit();
        string text = L10N.GetJavaString(fighter == null ? _key : _key + ".player")
            .Replace(VictimMark, NameOf(victim));
        return new ClientboundChatPacket(fighter == null ? text : text.Replace(FighterMark, NameOf(fighter)),
            ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;

    private static string NameOf(LivingEntity fighter)
    {
        string name = fighter.GetNetworkName();
        return name.Length > 0 ? name : MinecraftApp.Instance.GetEntityName(fighter.GetType(), -1);
    }
}
