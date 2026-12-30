using ConsolesForever.Items.Enchantments;

namespace ArcAether.Gear;

internal interface IChoosesEnchantments
{
    bool Accepts(Enchantment enchantment, bool isUsual);
}
