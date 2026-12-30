using Arc.Api.Entity;
using ArcCurios;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories;

internal static class PunchGloves
{
    private static readonly ModifierId s_punch = AttributeModifierIds.Get(AetherRegistry.Id("base_punch_damage"));

    internal static void Register() => CurioChangeCallback.Event.Register(Change);

    internal static void Wear(Player attacker)
    {
        ItemInstance gloves = Curios.Of(attacker).Get(CurioSlots.Hands);
        if (!attacker.Level.IsClientSide && gloves.GetItem() is GlovesItem)
            gloves.HurtAndBreak(1, attacker);
    }

    private static void Change(Player player, CurioSlotType type, int index, ItemInstance previous,
        ItemInstance current)
    {
        if (type.Id != CurioSlots.Hands)
            return;
        AttributeInstance damage = player.GetAttribute(SharedMonsterAttributes.AttackDamage);
        damage.RemoveModifier(s_punch);
        if (current.GetItem() is GlovesItem gloves)
            damage.AddModifier(new AttributeModifier(s_punch, gloves.GetPunchDamage(current), 0));
    }
}
