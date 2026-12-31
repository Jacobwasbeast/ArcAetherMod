using ArcAether.Ground;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters;

public abstract class DaylightMonster : AetherMonster
{
    private const int DimLight = 8;

    protected DaylightMonster(Level level) : base(level)
    {
    }

    protected virtual int DarkestLight => DimLight;

    protected bool IsOnGrass => Level.GetBlock(new BlockPos(this).Below()) == AetherGround.Grass;

    public override bool IsDarkEnoughToSpawn() => Level.GetRawBrightness(new BlockPos(this)) > DarkestLight;

    public override float GetWalkTargetValue(BlockPos pos) => 0.0f;

    public override bool IsPreventingPlayerRest(Player player) => false;

    public override void UpdateNoActionTime()
    {
    }
}
