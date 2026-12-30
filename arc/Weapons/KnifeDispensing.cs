using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Weapons;

internal sealed class KnifeDispensing : AbstractProjectileDispenseBehavior
{
    private const float Uncertainty = 1.5f;

    public override float GetUncertainty() => Uncertainty;

    public override IProjectile GetProjectile(Level level, IPosition position, ItemInstance itemInstance)
    {
        var knife = new ThrownKnife(level);
        knife.SetPos(position.GetX(), position.GetY(), position.GetZ());
        return knife;
    }
}
