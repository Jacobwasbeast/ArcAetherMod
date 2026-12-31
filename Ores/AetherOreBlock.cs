using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Ores;

public sealed class AetherOreBlock : DoubleDropBlock
{
    private readonly int _leastExperience;
    private readonly int _mostExperience;

    internal AetherOreBlock(int leastExperience, int mostExperience) : base(Material.Stone, MaterialColor.Cloth)
    {
        _leastExperience = leastExperience;
        _mostExperience = mostExperience;
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        base.SpawnResources(level, pos, state, chance, lootBonus);
        PopExperience(level, pos, Mth.NextInt(level.Random, _leastExperience, _mostExperience));
    }
}
