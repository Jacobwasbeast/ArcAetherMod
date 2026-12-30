using System.Collections.Generic;
using Arc.Api.Entity.Event;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Armour;

internal static class AetherArmour
{
    private static readonly Dictionary<(ArmourMetal, EquipmentSlot), Item> s_pieces = new();

    internal static Item Get(ArmourMetal metal, EquipmentSlot slot) => s_pieces[(metal, slot)];

    internal static void Register()
    {
        WearerMotion.Register();
        PhoenixCooling.Register();
        AddSet(ArmourMetal.Zanite);
        AddSet(ArmourMetal.Gravitite);
        AddSet(ArmourMetal.Valkyrie);
        AddSet(ArmourMetal.Neptune);
        AddSet(ArmourMetal.Phoenix);
        foreach (EquipmentSlot slot in ArmourMetal.Phoenix.Slots)
            Get(ArmourMetal.Phoenix, slot).FireResistant();
        AddSet(ArmourMetal.Obsidian);
        Add(ArmourMetal.Sentry, EquipmentSlot.Feet);
        ServerLivingEntityEvents.AllowDamage.Register(WornArmour.AllowDamage);
    }

    private static void AddSet(ArmourMetal metal) =>
        Add(metal, EquipmentSlot.Head, EquipmentSlot.Chest, EquipmentSlot.Legs, EquipmentSlot.Feet);

    private static void Add(ArmourMetal metal, params EquipmentSlot[] slots)
    {
        metal.Slots = slots;
        foreach (EquipmentSlot slot in slots)
            s_pieces[(metal, slot)] = AetherRegistry.AddItem(metal.Name + "_" + NameOf(slot),
                new AetherArmourItem(metal, slot), AetherShelves.EquipmentAndUtilities);
    }

    private static string NameOf(EquipmentSlot slot)
    {
        if (slot == EquipmentSlot.Head)
            return "helmet";
        if (slot == EquipmentSlot.Chest)
            return "chestplate";
        return slot == EquipmentSlot.Legs ? "leggings" : "boots";
    }
}
