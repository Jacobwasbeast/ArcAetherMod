using Arc;
using ArcAether.Buckets;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Util.Text;

namespace ArcAether.Hooks;

[Mixin(typeof(Cow))]
public static class CowBucketHooks
{
    [Inject("GetInteractTooltip", At.Return)]
    public static void Hint(Cow self, EntityTooltipDataHolder tooltipData, ref CallbackInfo ci, ref string result)
    {
        if (AnimalBuckets.CanMilk(self, tooltipData.ItemInstance))
            result = StringId.TooltipsMilk;
    }
}
