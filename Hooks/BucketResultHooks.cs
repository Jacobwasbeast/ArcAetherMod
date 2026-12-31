using Arc;
using ArcAether.Buckets;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;

namespace ArcAether.Hooks;

[Mixin(typeof(BucketItem))]
public static class BucketResultHooks
{
    [Inject("CreateResultItem", At.Head)]
    public static void KeepSkyroot(BucketItem self, ItemInstance itemInstance, Player player, ref Item item,
        Entity entity, ref CallbackInfo ci, ref ItemInstance result)
    {
        if (self is SkyrootBucketItem)
            item = SkyrootBuckets.GetTwin(item);
    }
}
