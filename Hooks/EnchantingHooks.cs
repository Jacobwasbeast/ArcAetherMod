using Arc;
using ArcAether.Gear;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Hooks;

[Mixin(typeof(Enchantment))]
public static class EnchantingHooks
{
    [Inject("CanBeOffered", At.Return)]
    public static void Offering(Enchantment self, ItemInstance itemInstance, ref CallbackInfo ci, ref bool result) =>
        Choose(self, itemInstance, ref result);

    [Inject("CanEnchant", At.Return)]
    public static void Enchanting(Enchantment self, ItemInstance itemInstance, ref CallbackInfo ci,
        ref bool result) => Choose(self, itemInstance, ref result);

    private static void Choose(Enchantment enchantment, ItemInstance stack, ref bool result)
    {
        if (stack.GetItem() is IChoosesEnchantments chooser)
            result = chooser.Accepts(enchantment, result);
    }
}
