using Arc;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(Player))]
public static class HeldRiderHooks
{
    [WrapCall("RideTick", "Entity::IsSneaking")]
    public static bool Dismounting(Entity rider, ref bool result)
    {
        if (rider.GetVehicle() is not ISteadyMount { HoldsRider: true })
            return true;
        result = false;
        return false;
    }
}
