using Arc;
using ArcAether.Furniture;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;

namespace ArcAether.Hooks;

[Mixin(typeof(BedBlock))]
public static class BedKindHooks
{
    [Inject("IsBed", At.Head)]
    public static void KnowOurs(Block block, ref CallbackInfo ci, ref bool result)
    {
        if (block is not SkyrootBedBlock)
            return;
        result = true;
        ci.Cancel();
    }
}
