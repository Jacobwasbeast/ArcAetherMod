using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcAether.Armour;

public sealed class AetherArmourItem : ArmorItem
{
    internal AetherArmourItem(ArmourMetal metal, EquipmentSlot slot) : base(metal.Material, slot) => Metal = metal;

    internal ArmourMetal Metal { get; }

    public override Rarity GetRarity(ItemInstance itemInstance) => Metal.GetRarity(itemInstance);

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        Metal.Repairs(repairItem);
}
