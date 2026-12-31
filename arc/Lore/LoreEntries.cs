using ArcAether.Weapons;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcAether.Lore;

internal static class LoreEntries
{
    private const string Prefix = "lore.";
    private const string JebKey = "lore.item.aether.hammer_of_jeb";

    internal static string Find(ItemInstance subject) =>
        subject.IsEmpty() ? string.Empty : L10N.GetJavaString(GetKey(subject)) ?? string.Empty;

    private static string GetKey(ItemInstance subject) =>
        subject.GetItem() is KingbdogzHammerItem && KingbdogzHammerItem.IsJeb(subject)
            ? JebKey
            : Prefix + subject.GetItem().GetDescriptionId(subject);
}
