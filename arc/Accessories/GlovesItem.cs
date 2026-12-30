using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Nbt;

namespace ArcAether.Accessories;

public sealed class GlovesItem : AccessoryItem
{
    private const string DisplayTag = "display";
    private const string ColourTag = "color";
    private const int UndyedLeather = 0xA06540;

    private readonly GloveKind _kind;

    internal GlovesItem(GloveKind kind) : base(AccessoryAbility.None, kind.Material.EquipSound, kind.Durability,
        kind.IsLoot) => _kind = kind;

    internal bool IsDyeable => _kind.Material == ArmorMaterial.Leather;

    internal bool IsGold => _kind.Material == ArmorMaterial.Gold;

    public override int GetEnchantmentValue() => _kind.Material.EnchantmentValue;

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        _kind.Repairs(repairItem);

    internal double GetPunchDamage(ItemInstance stack) => _kind.GetPunchDamage(stack);

    internal static bool IsDyed(ItemInstance stack) =>
        stack.HasTag() && stack.Tag.GetCompound(DisplayTag).Contains(ColourTag);

    internal static int GetColour(ItemInstance stack) =>
        IsDyed(stack) ? stack.Tag.GetCompound(DisplayTag).GetInt(ColourTag) : UndyedLeather;

    internal static void ClearColour(ItemInstance stack) => stack.Tag.GetCompound(DisplayTag).Remove(ColourTag);

    internal static void SetColour(ItemInstance stack, int colour) =>
        ((CompoundTag)stack.GetOrCreateTagElement(DisplayTag)).PutInt(ColourTag, colour);
}
