using Arc.Api.Attachments;
using Arc.Api.Tags;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal static class GentleLightning
{
    private static readonly Tag<Item> s_keys = TagRegistry.Item(AetherRegistry.Id("dungeon_keys"));

    private static AttachmentType<object> s_sparesItems;

    internal static void Register() =>
        s_sparesItems = AttachmentRegistry.Create<object>(AetherRegistry.Id("spares_items")).Register();

    internal static void SpareItems(this LightningBolt bolt) => bolt.Attachments().Set(s_sparesItems, bolt);

    internal static bool Spares(LightningBolt bolt, Entity struck) => struck is ItemEntity item &&
        (s_keys.Contains(item.GetItem().GetItem()) || bolt.Attachments().Has(s_sparesItems));
}
