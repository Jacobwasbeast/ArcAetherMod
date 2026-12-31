using Arc;
using ArcAether.Buckets;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals.Water;
using ConsolesForever.Util.Text;

namespace ArcAether.Hooks;

[Mixin(typeof(Fish))]
public static class FishBucketHooks
{
    [Inject("GetInteractTooltip", At.Return)]
    public static void Hint(Fish self, EntityTooltipDataHolder holder, ref CallbackInfo ci, ref string result)
    {
        if (AnimalBuckets.CanCatch(self, holder.ItemInstance))
            result = StringId.TooltipsCollect;
    }
}
