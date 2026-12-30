using Arc.Api.Entity;
using ConsolesForever.Items;

namespace ArcAether.Darts;

internal sealed class DartKind
{
    private const float Width = 0.5f;
    private const int Range = 64;
    private const int TicksPerUpdate = 20;

    private DartKind(string name, double damage, Rarity rarity, int poisonTicks)
    {
        Name = name;
        Damage = damage;
        Rarity = rarity;
        PoisonTicks = poisonTicks;
    }

    internal static DartKind Golden { get; } = new("golden_dart", 0.5, Rarity.Common, 0);

    internal static DartKind Poison { get; } = new("poison_dart", 0.25, Rarity.Common, 200);

    internal static DartKind Needle { get; } = new("poison_needle", 0.25, Rarity.Common, 500);

    internal static DartKind Enchanted { get; } = new("enchanted_dart", 1.5, Rarity.Rare, 0);

    internal static DartKind[] All { get; } = { Golden, Poison, Enchanted };

    internal string Name { get; }

    internal double Damage { get; }

    internal Rarity Rarity { get; }

    internal int PoisonTicks { get; }

    internal EntityType<Dart> Type { get; private set; }

    internal Item Item { get; private set; }

    internal StuckDarts Stuck { get; private set; }

    internal void Register()
    {
        RegisterType();
        Item = AetherRegistry.AddItem(Name, new DartItem(this), AetherShelves.EquipmentAndUtilities);
        AetherRegistry.AddItem(Name + "_shooter", new DartShooterItem(this), AetherShelves.EquipmentAndUtilities);
        Stuck = new StuckDarts(Name);
    }

    internal void RegisterItemless(DartKind twin)
    {
        RegisterType();
        Item = Items.Arrow;
        Stuck = twin.Stuck;
    }

    private void RegisterType()
    {
        Type = AetherRegistry.AddEntity<Dart>(Name, (type, level) => new Dart(level, this), Width, Range,
            TicksPerUpdate);
        Dart.DefineData(this);
    }
}
