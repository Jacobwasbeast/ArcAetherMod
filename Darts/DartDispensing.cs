using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Darts;

internal sealed class DartDispensing : AbstractProjectileDispenseBehavior
{
    private readonly DartKind _kind;

    internal DartDispensing(DartKind kind) => _kind = kind;

    public override IProjectile GetProjectile(Level level, IPosition position, ItemInstance itemInstance)
    {
        var dart = new Dart(level, _kind);
        dart.SetPos(position.GetX(), position.GetY(), position.GetZ());
        dart.SetNoGravity(true);
        dart.SetPickup(AbstractRotatedItemProjectilePickup.Allowed);
        return dart;
    }
}
