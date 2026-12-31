using Arc;
using ArcAether.Freezing;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(LiquidBlock))]
public static class StillFrostHooks
{
    [Inject("OnPlace", At.Head)]
    public static void Settling(LiquidBlock self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci)
    {
        if (!Level.IsGenerating() && Frost.ChillsLiquid(level, pos))
            ci.Cancel();
    }
}
