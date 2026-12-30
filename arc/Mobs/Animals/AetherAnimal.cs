using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Animals;

public abstract class AetherAnimal : Animal
{
    private const float StepVolume = 0.15f;

    protected AetherAnimal(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Kind.Width, Kind.Height);
        SpawnableBlock = AetherGround.Grass;
    }

    internal abstract MobKind Kind { get; }

    public override ulong GetType() => Kind.GameType;

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

    public override void PlayStepSound(BlockPos pos, Block block)
    {
        if (Kind.Voice.Step == null)
            base.PlayStepSound(pos, block);
        else
            PlaySound(Kind.Voice.Step, StepVolume, 1.0f);
    }

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
        if (!Kind.IsFallProof)
            base.CauseFallDamage(fallDistance, damageMultiplier);
    }

    protected void SoftenFall()
    {
        if (Yd > -0.5 && FallDistance > 1.0f)
            FallDistance = 1.0f;
    }
}
