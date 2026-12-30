using Arc;
using ArcAether.Weapons;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Hooks;

[Mixin(typeof(Enchantment))]
public static class LanceEnchantingHooks
{
    [Inject("CanBeOffered", At.Return)]
    public static void Offering(Enchantment self, ItemInstance itemInstance, ref CallbackInfo ci, ref bool result) =>
        result = result && Suits(self, itemInstance);

    [Inject("CanEnchant", At.Return)]
    public static void Enchanting(Enchantment self, ItemInstance itemInstance, ref CallbackInfo ci,
        ref bool result) => result = result && Suits(self, itemInstance);

    private static bool Suits(Enchantment enchantment, ItemInstance stack) =>
        enchantment != Enchantments.SweepingEdge || stack.GetItem() is not AetherSwordItem { Sweeps: false };
}
