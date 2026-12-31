using Arc;
using ArcAether.Parachutes;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;

namespace ArcAether.Hooks;

[Mixin(typeof(LivingEntityRenderer))]
public static class StandingRiderHooks
{
    [WrapCall("Render", "Entity::IsPassenger")]
    public static bool Sitting(Entity rider, ref bool result)
    {
        if (rider.GetVehicle() is not Parachute)
            return true;
        result = false;
        return false;
    }
}
