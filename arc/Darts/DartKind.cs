using Arc.Api.Entity;
using ConsolesForever.Items;

namespace ArcAether.Darts;

internal sealed class DartKind
{
    private const float Width = 0.5f;
    private const int Range = 64;
    private const int TicksPerUpdate = 20;

    private DartKind(string name, double damage, Rarity rarity, bool isPoison)
    {
        Name = name;
        Damage = damage;
        Rarity = rarity;
        IsPoison = isPoison;
    }

    internal static DartKind Golden { get; } = new("golden_dart", 0.5, Rarity.Common, false);

    internal static DartKind Poison { get; } = new("poison_dart", 0.25, Rarity.Common, true);

    internal static DartKind Enchanted { get; } = new("enchanted_dart", 1.5, Rarity.Rare, false);

    internal static DartKind[] All { get; } = { Golden, Poison, Enchanted };

    internal string Name { get; }

    internal double Damage { get; }

    internal Rarity Rarity { get; }

    internal bool IsPoison { get; }

    internal EntityType<Dart> Type { get; private set; }

    internal Item Item { get; private set; }

    internal StuckDarts Stuck { get; private set; }

    internal void Register()
    {
        Type = AetherRegistry.AddEntity<Dart>(Name, (type, level) => new Dart(level, this), Width, Range,
            TicksPerUpdate);
        Item = AetherRegistry.AddItem(Name, new DartItem(this), AetherShelves.EquipmentAndUtilities);
        AetherRegistry.AddItem(Name + "_shooter", new DartShooterItem(this), AetherShelves.EquipmentAndUtilities);
        Stuck = new StuckDarts(Name);
    }
}
