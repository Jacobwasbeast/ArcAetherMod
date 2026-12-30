using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using System.Collections.Generic;

namespace ArcAether.Ground;

internal sealed class GroundChanges
{
    private readonly List<GroundChange> _changes = new();

    private GroundChanges(params GroundChange[] changes) => _changes.AddRange(changes);

    internal static GroundChanges ForAmbrosium() =>
        new(new GroundChange(AetherGround.Grass, AetherGround.EnchantedGrass));

    internal static GroundChanges ForSwetBalls() => new(
        new GroundChange(AetherGround.Dirt, AetherGround.Grass),
        new GroundChange(Blocks.Dirt, Blocks.Mycelium, Biome.MushroomIsland),
        new GroundChange(Blocks.Dirt, Blocks.GrassBlock),
        new GroundChange(Blocks.GrassBlock, Blocks.Podzol, Biome.MegaTaiga, Biome.MegaSpruceTaiga,
            Biome.BambooJungle),
        new GroundChange(Blocks.Netherrack, Blocks.CrimsonNylium, Biome.CrimsonForest),
        new GroundChange(Blocks.Netherrack, Blocks.WarpedNylium, Biome.WarpedForest));

    internal GroundChange Find(Level level, BlockPos pos)
    {
        foreach (GroundChange change in _changes)
            if (change.Fits(level, pos))
                return change;
        return null;
    }
}
