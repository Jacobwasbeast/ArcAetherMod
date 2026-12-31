using Arc.Api.Loot;
using Arc.Api.ObjectBuilder;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using Arc.Api.Entity;

namespace ArcAether.Presents;

internal static class AetherPresents
{
    private const float Hardness = 0.1f;
    private const float Size = 0.98f;
    private const int Range = 160;
    private const int TicksPerUpdate = 10;

    internal static Block Block { get; private set; }

    internal static EntityType<TntPresent> TntType { get; private set; }

    internal static void Register()
    {
        Block = BuildingBlocks.AddCube("present",
            ArcBlockSettings.Of(Material.Wool, MaterialColor.ColorGreen).Strength(Hardness).Sounds(SoundType.Cloth),
            AetherShelves.NaturalBlocks);
        TntType = AetherRegistry.AddEntity<TntPresent>("tnt_present", (type, level) => new TntPresent(level), Size,
            Range, TicksPerUpdate);
        TntPresent.DefineData();
        LootFunctionRegistry.Register(AetherRegistry.Id("spawn_tnt"), data => new SpawnTntFunction(data.Conditions));
        LootFunctionRegistry.Register(AetherRegistry.Id("spawn_xp"), data => new SpawnXpFunction(data.Conditions));
    }
}
