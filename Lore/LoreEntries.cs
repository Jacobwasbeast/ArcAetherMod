using ArcAether.Banners;
using ArcAether.Weapons;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcAether.Lore;

internal static class LoreEntries
{
    private const string Prefix = "lore.";
    private const string JebKey = "lore.item.aether.hammer_of_jeb";
    private const string BannerKey = "lore.item.aether.swet_banner";

    internal static string Find(ItemInstance subject) =>
        subject.IsEmpty() ? string.Empty : L10N.GetJavaString(GetKey(subject)) ?? string.Empty;

    private static string GetKey(ItemInstance subject)
    {
        if (subject.GetItem() is KingbdogzHammerItem && KingbdogzHammerItem.IsJeb(subject))
            return JebKey;
        return SwetBanner.Is(subject) ? BannerKey : Prefix + subject.GetItem().GetDescriptionId(subject);
    }
}
