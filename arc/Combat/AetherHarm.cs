using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcAether.Combat;

internal sealed class AetherHarm : DamageSource
{
    private readonly string _name;

    private AetherHarm(string name) : base(ChatPacketMessage.DeathGeneric, ChatPacketMessage.DeathGeneric) =>
        _name = name;

    internal static DamageSource Inebriation { get; } = new AetherHarm("inebriation").BypassArmor();

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity victim)
    {
        LivingEntity fighter = victim.GetKillCredit();
        return DeathWords.Compose(fighter == null ? _name : _name + ".player", victim, fighter);
    }

    public override DamageSource Copy() => this;
}
