using Arc.Api.Tags;
using ArcAether.Materials;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcAether.Armour;

internal sealed class ArmourMetal
{
    private static readonly int[] s_light = { 2, 5, 6, 2 };
    private static readonly int[] s_heavy = { 3, 6, 8, 3 };

    private readonly Tag<Item> _repairs;

    private ArmourMetal(string name, int durability, int[] protection, int enchantability, float toughness,
        ArmourAbility ability, bool isLoot = true)
    {
        Name = name;
        Material = new ArmorMaterial(AetherMod.Id + ":" + name, durability, protection, enchantability,
            AetherRegistry.AddSound("item.armor.equip_" + name), toughness, 0.0f);
        Ability = ability;
        _repairs = TagRegistry.Item(AetherRegistry.Id(name + "_repairing"));
        IsLoot = isLoot;
    }

    internal static ArmourMetal Zanite { get; } =
        new("zanite", 15, s_light, 9, 0.0f, ArmourAbility.None, false);

    internal static ArmourMetal Gravitite { get; } =
        new("gravitite", 33, s_heavy, 10, 2.0f, new GravititeArmour(), false);

    internal static ArmourMetal Valkyrie { get; } = new("valkyrie", 33, s_heavy, 10, 2.0f, new ValkyrieArmour());

    internal static ArmourMetal Neptune { get; } = new("neptune", 15, s_light, 10, 1.0f, new NeptuneArmour());

    internal static ArmourMetal Phoenix { get; } = new("phoenix", 33, s_heavy, 10, 2.0f, new PhoenixArmour());

    internal static ArmourMetal Obsidian { get; } = new("obsidian", 37, s_heavy, 15, 3.0f, ArmourAbility.None);

    internal static ArmourMetal Sentry { get; } = new("sentry", 15, s_light, 9, 0.0f, new SentryArmour());

    internal string Name { get; }

    internal ArmorMaterial Material { get; }

    internal ArmourAbility Ability { get; }

    internal bool IsLoot { get; }

    internal EquipmentSlot[] Slots { get; set; }

    internal Item Gloves { get; set; }

    internal bool Repairs(ItemInstance stack) => _repairs.Contains(stack.GetItem());

    internal Rarity GetRarity(ItemInstance stack)
    {
        if (IsLoot)
            return AetherRarity.Loot;
        return stack.IsEnchanted() ? Rarity.Rare : Rarity.Common;
    }
}
