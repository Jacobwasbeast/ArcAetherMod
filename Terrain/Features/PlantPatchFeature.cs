using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain.Features;

internal sealed class PlantPatchFeature : Feature
{
    private const int Spread = 8;
    private const int Rise = 4;

    private readonly Block _plant;
    private readonly int _tries;

    internal PlantPatchFeature(Block plant, int tries) : base(false)
    {
        _plant = plant;
        _tries = tries;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        BlockState state = NaturalState.Of(_plant);
        bool isPlaced = false;
        for (int i = 0; i < _tries; ++i)
        {
            BlockPos pos = origin.Offset(random.NextInt(Spread) - random.NextInt(Spread),
                random.NextInt(Rise) - random.NextInt(Rise), random.NextInt(Spread) - random.NextInt(Spread));
            if (!level.IsEmptyBlock(pos) || !_plant.MayPlace(level, pos))
                continue;
            if (_plant is DoublePlantBlock tall)
                tall.PlaceAt(level, pos, Block.UpdateClients);
            else
                SetBlock(level, pos, state, Block.UpdateClients);
            isPlaced = true;
        }

        return isPlaced;
    }
}
