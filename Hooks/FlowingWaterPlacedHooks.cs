using Arc;
using ArcAether.Portals;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(DynamicLiquidBlock))]
public static class FlowingWaterPlacedHooks
{
    [Inject("OnPlace", At.Return)]
    public static void Placed(DynamicLiquidBlock self, Level level, BlockPos pos, BlockState state,
        ref CallbackInfo ci)
    {
        if (level is ServerLevel server && self.Material == Material.Water)
            PortalLighter.Light(server, pos);
    }
}
