using Arc;
using ArcAether.Ground;
using ConsolesForever.Entities;

namespace ArcAether.Hooks;

[Mixin(typeof(LivingEntity))]
public static class WalkingSlickHooks
{
    private const float AirDrag = 0.91f;

    [Inject("GetFrictionForTravel", At.Return)]
    public static void Slipping(LivingEntity self, ref CallbackInfo ci, ref float result)
    {
        if (SlickGround.IsTooFast(self) && SlickGround.IsUnder(self))
            result = SlickGround.FastFriction * AirDrag;
    }
}
