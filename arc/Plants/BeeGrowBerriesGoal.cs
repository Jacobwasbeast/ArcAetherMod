using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Levels;

namespace ArcAether.Plants;

internal sealed class BeeGrowBerriesGoal : GrowCropGoal
{
    private const int GrowOdds = 30;
    private const int Reach = 2;

    internal BeeGrowBerriesGoal(Bee bee) : base(bee)
    {
    }

    public override string GetName() => "BeeGrowBerries";

    public override void Tick()
    {
        if (Bee.Random.NextInt(GrowOdds) != 0)
            return;
        for (int i = 1; i <= Reach; ++i)
        {
            BlockPos pos = new BlockPos(Bee).Below(i);
            BlockState state = Bee.Level.GetBlockState(pos);
            if (state.GetBlock() != AetherPlants.BerryBushStem)
                continue;
            Bee.Level.LevelEvent(LevelEvent.ParticlesPlantGrowth, pos, 0);
            Bee.Level.SetBlockAndUpdate(pos, AetherPlants.BerryBush.Matching(state));
            ++Bee.NumCropsGrownSincePollination;
        }
    }
}
