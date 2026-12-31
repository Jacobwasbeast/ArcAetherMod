using System.Collections.Generic;
using Arc.Api.Entity.Event;
using Arc.Api.Event.Player;
using Arc.Api.Loot;
using Arc.Api.Recipes;
using ArcAether.Accessories.Abilities;
using ArcAether.Armour;
using ConsolesForever.Items;

namespace ArcAether.Accessories;

internal static class AetherAccessories
{
    private const int ZaniteRingUses = 49;
    private const int ZanitePendantUses = 98;
    private const int IceRingUses = 125;
    private const int IcePendantUses = 250;
    private const int ShieldUses = 512;
    private const string ZaniteRepairs = "zanite_repairing";
    private const string IceRepairs = "ice_repairing";

    internal static List<GlovesItem> Gloves { get; } = new();

    internal static List<Item> Pendants { get; } = new();

    internal static List<Item> Capes { get; } = new();

    internal static Item ShieldOfRepulsion { get; private set; }

    internal static Item InvisibilityCloak { get; private set; }

    internal static void Register()
    {
        AccessorySlots.Request();
        LongStride.Register();
        Repulsion.Register();
        Accessories.InvisibilityCloak.Register();
        PunchGloves.Register();
        RegisterRings();
        RegisterPendants();
        RegisterGloves();
        RegisterCapes();
        RegisterTrinkets();
        ServerLivingEntityEvents.AllowDamage.Register(WornAccessories.AllowDamage);
        ServerLivingEntityEvents.AfterDamage.Register((victim, source, dealt, taken, blocked) =>
            Accessories.InvisibilityCloak.Reveal(victim, source));
        PlayerBlockBreakEvents.After.Register(WornAccessories.AfterDigging);
        CraftingRecipeTypeRegistry.Register(AetherRegistry.Id("dye_gloves"), json => new GloveDyeRecipe());
        LootTableEvents.ModifyDrops.Register(GloveLoot.Swap);
    }

    private static void RegisterRings()
    {
        Add("iron_ring", AccessoryAbility.None);
        Add("golden_ring", AccessoryAbility.None);
        Add("zanite_ring", new HasteAbility(), ZaniteRingUses, ZaniteRepairs);
        Add("ice_ring", new FreezingAbility(), IceRingUses, IceRepairs);
    }

    private static void RegisterPendants()
    {
        Pendants.Add(Add("iron_pendant", AccessoryAbility.None));
        Pendants.Add(Add("golden_pendant", AccessoryAbility.None));
        Pendants.Add(Add("zanite_pendant", new HasteAbility(), ZanitePendantUses, ZaniteRepairs));
        Pendants.Add(Add("ice_pendant", new FreezingAbility(), IcePendantUses, IceRepairs));
    }

    private static void RegisterGloves()
    {
        foreach (GloveKind kind in GloveKind.All)
        {
            GlovesItem gloves = AetherRegistry.AddItem(kind.Name + "_gloves", new GlovesItem(kind),
                AetherShelves.ArmourAndAccessories);
            if (kind.ResistsFire)
                gloves.FireResistant();
            if (kind.Metal != null)
                kind.Metal.Gloves = gloves;
            Gloves.Add(gloves);
        }
    }

    private static void RegisterCapes()
    {
        foreach (string colour in new[] { "red", "blue", "yellow", "white", "swet" })
            Capes.Add(AddCape(colour + "_cape", AccessoryAbility.None, false));
        Capes.Add(AddCape("agility_cape", new StridingAbility(), true));
        Capes.Add(AddCape("valkyrie_cape", new FeatherAbility(), true));
        InvisibilityCloak = AddLoot("invisibility_cloak", AccessoryAbility.None);
    }

    private static void RegisterTrinkets()
    {
        AddLoot("golden_feather", new FeatherAbility());
        AddLoot("regeneration_stone", new RegenerationAbility());
        AddLoot("iron_bubble", new BreathAbility());
        ShieldOfRepulsion = AddLoot("shield_of_repulsion", new RepulsionAbility(), ShieldUses);
    }

    private static Item Add(string name, AccessoryAbility ability, int uses = 0, string repairs = null) =>
        Shelve(name, new AccessoryItem(ability, AccessorySounds.Get(name), uses) { RepairTag = repairs });

    private static Item AddCape(string name, AccessoryAbility ability, bool isLoot) =>
        Shelve(name, new AccessoryItem(ability, AccessorySounds.Cape, 0, isLoot));

    private static Item AddLoot(string name, AccessoryAbility ability, int uses = 0) =>
        Shelve(name, new AccessoryItem(ability, AccessorySounds.Generic, uses, true));

    private static Item Shelve(string name, AccessoryItem item) =>
        AetherRegistry.AddItem(name, item, AetherShelves.ArmourAndAccessories);
}
