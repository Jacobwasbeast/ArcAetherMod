using Arc.Api.Attachments;
using Arc.Api.Content;
using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.GameRules;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util;

namespace ArcAether.Boats;

internal static class SkyrootBoats
{
    private const int Fuel = 1200;
    private const int MostAtOnce = 40;
    private const int PlankScraps = 3;
    private const int StickScraps = 2;
    private const string ChestTag = "Chest";

    private static Item s_boat;
    private static Item s_chestBoat;
    private static AttachmentType<BoatHull> s_hull;
    private static AttachmentType<NonNullList<ItemInstance>> s_cargo;

    internal static void Register()
    {
        s_hull = AttachmentRegistry.Create<BoatHull>(AetherRegistry.Id("boat_hull"))
            .Persistent((tag, hull) => tag.PutBoolean(ChestTag, hull.HasChest),
                tag => BoatHull.Of(tag.GetBoolean(ChestTag)))
            .Synced((buffer, hull) => buffer.WriteBoolean(hull.HasChest), buffer => BoatHull.Of(buffer.ReadBoolean()))
            .Register();
        s_cargo = AttachmentRegistry.Create<NonNullList<ItemInstance>>(AetherRegistry.Id("boat_cargo"))
            .InitialValue(BoatChest.MakeItems)
            .Persistent((tag, items) => ContainerHelper.SaveAllItems(tag, items), BoatChest.Load).Register();
        s_boat = AddItem("skyroot_boat", BoatHull.Plain);
        s_chestBoat = AddItem("skyroot_chest_boat", BoatHull.WithChest);
    }

    internal static BoatHull Of(Boat boat) => boat.Attachments().Get(s_hull);

    internal static bool HasChest(Entity entity) => entity is Boat boat && Of(boat) is { HasChest: true };

    internal static Item GetItem(BoatHull hull) => hull.HasChest ? s_chestBoat : s_boat;

    internal static Boat Make(Level level, BoatHull hull)
    {
        var boat = new Boat(level);
        boat.Attachments().Set(s_hull, hull);
        return boat;
    }

    internal static BoatChest GetChest(Boat boat) => new(boat, boat.Attachments().GetOrCreate(s_cargo));

    internal static void SpillCargo(Boat boat)
    {
        if (boat.Attachments().Has(s_cargo))
            Containers.DropContents(boat.Level, boat, GetChest(boat));
    }

    internal static void Smash(Boat boat, BoatHull hull)
    {
        boat.CauseFallDamage(boat.FallDistance, 1.0f);
        boat.FallDistance = 0.0f;
        SpillCargo(boat);
        boat.Remove();
        if (!boat.Level.GetGameRules().GetBoolean((int)GameRulesRule.Doentitydrops))
            return;
        boat.SpawnAtLocation(new ItemInstance(SkyrootWood.Planks, PlankScraps), 0.0f);
        boat.SpawnAtLocation(Items.Stick, StickScraps, 0.0f);
        if (hull.HasChest)
            boat.SpawnAtLocation(new ItemInstance(Blocks.Chest), 0.0f);
    }

    internal static bool HasTooMany(Level level) =>
        level.CountInstanceOf(EntityType.Boat, true, null, null) >= MostAtOnce;

    private static Item AddItem(string name, BoatHull hull)
    {
        Item item = AetherRegistry.AddItem(name, new SkyrootBoatItem(hull), AetherShelves.EquipmentAndUtilities);
        FuelRegistry.Instance.Add(item, Fuel);
        DispenserBlock.DispenserRegistry.Add(item, new SkyrootBoatDispensing());
        return item;
    }
}
