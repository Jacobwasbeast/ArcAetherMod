using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Machines;

public sealed class IncubatorBlock : BurningBlock
{
    private protected override SoundEvent Crackle => Incubator.Crackle;
    private protected override float FlameHeight => 15.0f / 16.0f;

    public override BlockEntity NewBlockEntity(Level level, int data) => new IncubatorBlockEntity();

    private protected override void AddSparks(Level level, double x, double y, double z) =>
        level.AddParticle(ParticleType.ParticleFlame, x, y, z, 0.0, 0.0, 0.0, System.Array.Empty<int>());
}
