using Arc.Api.Content;
using Arc.Api.Entity;
using Arc.Api.Entity.Event;
using Arc.Api.Loot;
using ArcAether.Gear;
using ArcAether.Weapons.CloudStaff;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal static class AetherWeapons
{
    private const int SkyrootFuel = 200;
    private const float KnifeWidth = 0.25f;
    private const int Range = 64;
    private const int TicksPerUpdate = 10;

    internal static EntityType<ThrownKnife> KnifeType { get; private set; }

    internal static EntityType<HammerWave> HammerType { get; private set; }

    internal static Item Knife { get; private set; }

    internal static Item PhoenixBow { get; private set; }

    internal static void Register()
    {
        KnifeType = AetherRegistry.AddEntity<ThrownKnife>("lightning_knife",
            (type, level) => new ThrownKnife(level), KnifeWidth, Range, TicksPerUpdate);
        HammerType = AetherRegistry.AddEntity<HammerWave>("hammer_projectile",
            (type, level) => new HammerWave(level), HammerWave.Width, Range, TicksPerUpdate);
        HammerWave.DefineData();
        PhoenixArrows.Register();
        AddSwords();
        CloudStaffs.Register();
        Knife = Add("lightning_knife", new KnifeItem());
        PhoenixBow = Add("phoenix_bow", new PhoenixBowItem());
        DispenserBlock.DispenserRegistry.Add(Knife, new KnifeDispensing());
        ServerLivingEntityEvents.AfterDamage.Register(WeaponStrikes.AfterDamage);
        LootTableEvents.ModifyDrops.Register(WeaponStrikes.RepeatDrops);
    }

    private static void AddSwords()
    {
        FuelRegistry.Instance.Add(AddSword("skyroot_sword", GearMetal.Skyroot, new SkyrootWeapon()), SkyrootFuel);
        AddSword("holystone_sword", GearMetal.Holystone, new HolystoneWeapon());
        AddSword("zanite_sword", GearMetal.Zanite, new ZaniteWeapon());
        AddSword("gravitite_sword", GearMetal.Gravitite, new GravititeWeapon());
        Add("valkyrie_lance", new LanceItem());
        AddSword("flaming_sword", GearMetal.Flaming, new FlamingWeapon());
        AddSword("lightning_sword", GearMetal.Lightning, new LightningWeapon());
        AddSword("holy_sword", GearMetal.Holy, new HolyWeapon());
        AddSword("vampire_blade", GearMetal.Vampire, new VampireWeapon());
        AddSword("pig_slayer", GearMetal.PigSlayer, new PigSlayerWeapon());
        AddSword("candy_cane_sword", GearMetal.CandyCane, new CandyCaneWeapon());
        DispenserBlock.DispenserRegistry.Add(Add("hammer_of_kingbdogz", new KingbdogzHammerItem()),
            new HammerDispensing());
    }

    private static Item AddSword(string name, GearMetal metal, WeaponAbility ability) =>
        Add(name, new AetherSwordItem(metal, ability));

    private static Item Add(string name, Item weapon) =>
        AetherRegistry.AddItem(name, weapon, AetherShelves.EquipmentAndUtilities);
}
