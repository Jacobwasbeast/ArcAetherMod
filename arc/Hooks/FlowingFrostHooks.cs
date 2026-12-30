using Arc;
using ArcAether.Freezing;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(DynamicLiquidBlock))]
public static class FlowingFrostHooks
{
    [Inject("OnPlace", At.Head)]
    public static void Flowing(DynamicLiquidBlock self, Level level, BlockPos pos, BlockState state,
        ref CallbackInfo ci)
    {
        if (!Level.IsGenerating() && Frost.ChillsLiquid(level, pos))
            ci.Cancel();
    }
}
