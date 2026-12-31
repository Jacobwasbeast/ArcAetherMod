using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcAether.Combat;

internal sealed class AetherStrike : IndirectEntityDamageSource
{
    private readonly string _name;

    internal AetherStrike(string name, Entity direct, Entity fighter) : base(ChatPacketMessage.DeathGeneric,
        ChatPacketMessage.DeathGeneric, direct, fighter, null) => _name = name;

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity victim) =>
        DeathWords.Compose(_name, victim, GetEntity() ?? GetDirectEntity());

    public override DamageSource Copy() => this;
}
