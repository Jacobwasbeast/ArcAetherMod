using Arc;
using ArcAether.Portals;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(LiquidBlock))]
public static class WaterPlacedHooks
{
    [Inject("OnPlace", At.Return)]
    public static void Placed(LiquidBlock self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci)
    {
        if (level is ServerLevel server && self.Material == Material.Water)
            PortalLighter.Light(server, pos);
    }
}
