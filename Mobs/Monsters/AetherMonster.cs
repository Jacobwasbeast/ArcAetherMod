using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters;

public abstract class AetherMonster : Monster
{
    private const string TalkKey = "tooltip.aether.talk";

    protected AetherMonster(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Kind.Width, Kind.Height);
    }

    internal abstract MobKind Kind { get; }

    protected float Pace => (float)GetAttribute(SharedMonsterAttributes.MovementSpeed).GetValue();

    private protected string TalkPrompt => IsAggressive() ? null : TalkKey;

    public override ulong GetType() => Kind.GameType;

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
        if (!Kind.IsFallProof)
            base.CauseFallDamage(fallDistance, damageMultiplier);
    }
}
