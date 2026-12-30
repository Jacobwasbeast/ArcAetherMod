using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Machines;

public sealed class RefiningBlock : BurningBlock
{
    private const float SixPixels = 6.0f / 16.0f;

    private readonly RefiningKind _kind;

    internal RefiningBlock(RefiningKind kind) => _kind = kind;

    private protected override SoundEvent Crackle => _kind.Crackle;

    private protected override double CrackleChance => _kind.IsCold ? 1.0 : base.CrackleChance;

    private protected override float FlameHeight => SixPixels;

    public override BlockEntity NewBlockEntity(Level level, int data) => new RefiningBlockEntity(_kind);

    private protected override void AddSparks(Level level, double x, double y, double z) => level.AddParticle(
        _kind.IsCold ? ParticleType.ParticleSnowShovel : ParticleType.ParticleFlame, x, y, z, 0.0, 0.0, 0.0,
        System.Array.Empty<int>());
}
