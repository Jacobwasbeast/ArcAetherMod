using Arc.Api.Entity;
using ArcAether.Clouds;
using ConsolesForever.Blocks;
using System;

namespace ArcAether.Parachutes;

internal sealed class ParachuteKind
{
    private const float Size = 1.0f;
    private const int Range = 128;
    private const int TicksPerUpdate = 3;

    private readonly string _name;
    private readonly int _uses;
    private readonly Func<Block> _cloud;

    private ParachuteKind(string name, int uses, Func<Block> cloud)
    {
        _name = name;
        _uses = uses;
        _cloud = cloud;
    }

    internal static ParachuteKind Cold { get; } = new("cold_parachute", 1, () => AetherClouds.Cold);

    internal static ParachuteKind Golden { get; } = new("golden_parachute", 20, () => AetherClouds.Golden);

    internal EntityType<Parachute> Type { get; private set; }

    internal ParachuteItem Item { get; private set; }

    internal Block Cloud => _cloud();

    internal void Register()
    {
        Type = AetherRegistry.AddEntity<Parachute>(_name, (type, level) => new Parachute(level, this), Size, Range,
            TicksPerUpdate);
        Item = AetherRegistry.AddItem(_name, new ParachuteItem(this, _uses), AetherShelves.EquipmentAndUtilities);
    }
}
