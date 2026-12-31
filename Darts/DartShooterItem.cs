using ArcAether.Gear;
using ArcAether.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Text;

namespace ArcAether.Darts;

public sealed class DartShooterItem : Item, IChoosesEnchantments
{
    private const int LoadTicks = 10;
    private const float Speed = 3.1f;
    private const float Spread = 1.2f;
    private const double DamagePerPower = 0.5;

    private readonly DartKind _kind;

    internal DartShooterItem(DartKind kind)
    {
        _kind = kind;
        SetMaxStackSize(1);
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => _kind.Rarity;

    public override int GetUseDuration(ItemInstance itemInstance) => LoadTicks;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override bool IsEnchantable(ItemInstance itemInstance) => !itemInstance.IsEnchanted();

    public override int GetEnchantmentValue() => 1;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        CanShoot(tooltipData.Player) ? StringId.TooltipsDrawBow : null;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanShoot(player))
            return new InteractionResultHolder(InteractionResult.Fail, held);
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        if (entity is not Player player || !CanShoot(player))
            return itemInstance;
        if (!level.IsClientSide)
            Shoot(itemInstance, level, player);
        AetherSounds.PlayThrow(level, player, AetherSounds.DartShoot);
        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, itemInstance));
        return itemInstance;
    }

    bool IChoosesEnchantments.Accepts(Enchantment enchantment, bool isUsual) =>
        enchantment == Enchantments.PowerArrows || enchantment == Enchantments.PunchArrows;

    private bool CanShoot(Player player) => player.Abilities.Instabuild || !FindDart(player).IsEmpty();

    private ItemInstance FindDart(Player player)
    {
        if (player.GetOffhandItem().GetItem() == _kind.Item)
            return player.GetOffhandItem();
        for (uint slot = 0; slot < player.Inventory.GetContainerSize(); ++slot)
            if (player.Inventory.GetItem(slot).GetItem() == _kind.Item)
                return player.Inventory.GetItem(slot);
        return ItemInstance.Empty;
    }

    private void Shoot(ItemInstance shooter, Level level, Player player)
    {
        var dart = new Dart(level, _kind, player);
        dart.SetNoGravity(true);
        dart.ShootFromRotation(player, player.XRot, player.YRot, 0.0f, Speed, Spread);
        int power = EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.PowerArrows, shooter);
        if (power > 0)
            dart.SetBaseDamage(dart.BaseDamage + (power + 1) * DamagePerPower);
        dart.SetKnockback(EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.PunchArrows, shooter));
        dart.SetPickup(player.Abilities.Instabuild
            ? AbstractRotatedItemProjectilePickup.CreativeOnly
            : AbstractRotatedItemProjectilePickup.Allowed);
        level.AddEntity(dart);
        if (!player.Abilities.Instabuild)
            FindDart(player).Shrink(1);
    }
}
