using Arc.Api.Tags;
using ArcAether.Materials;
using ArcAether.Mobs;
using ArcCurios;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcAether.Accessories;

public class AccessoryItem : Item
{
    private const float SoundRange = 16.0f;

    private readonly SoundEvent _sound;
    private readonly bool _isLoot;

    internal AccessoryItem(AccessoryAbility ability, SoundEvent sound, int durability = 0, bool isLoot = false)
    {
        Ability = ability;
        _sound = sound;
        _isLoot = isLoot;
        SetMaxStackSize(1);
        SetMaxDamage(durability);
        DispenserBlock.DispenserRegistry.Add(this, new AccessoryDispensing());
    }

    internal AccessoryAbility Ability { get; }

    internal string RepairTag { get; init; }

    public override Rarity GetRarity(ItemInstance itemInstance)
    {
        if (_isLoot)
            return AetherRarity.Loot;
        return itemInstance.IsEnchanted() ? Rarity.Rare : Rarity.Common;
    }

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        RepairTag != null && TagRegistry.Item(AetherRegistry.Id(RepairTag)).Contains(repairItem.GetItem());

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        AccessorySlots.Find(tooltipData.Player, this) >= 0 ? StringId.TooltipsEquip : null;

    public override bool TestUse(Level level, Player player, InteractionHand hand) =>
        AccessorySlots.Find(player, this) >= 0;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        int slot = AccessorySlots.Find(player, this);
        if (slot < 0)
            return new InteractionResultHolder(InteractionResult.Fail, held);
        if (level.IsClientSide)
            return new InteractionResultHolder(InteractionResult.Success, held);
        CurioInventory worn = Curios.Of(player);
        ItemInstance replaced = worn.GetItem((uint)slot);
        worn.SetItem((uint)slot, held.Copy());
        PlayEquipSound(player);
        return new InteractionResultHolder(InteractionResult.Success, replaced);
    }

    internal void PlayEquipSound(Player wearer) => wearer.Level.PlaySound(null, wearer.X, wearer.Y, wearer.Z, _sound,
        SoundSource.Players, 1.0f, 1.0f, SoundRange);
}
