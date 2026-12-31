using ArcAether.Mobs.Animals;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Moas;

internal sealed class EggLaying
{
    private const int ShortestWait = 6000;
    private const float PitchSpread = 0.2f;

    private int _ticks;

    internal void Tick(Moa moa)
    {
        Random random = moa.Random;
        if (_ticks == 0)
            _ticks = ShortestWait + random.NextInt(ShortestWait);
        if (--_ticks > 0)
            return;
        moa.PlaySound(AetherAnimals.LayEgg, 1.0f,
            (random.NextFloat() - random.NextFloat()) * PitchSpread + 1.0f);
        moa.SpawnAtLocation(moa.Breed.Egg, 1);
    }
}
