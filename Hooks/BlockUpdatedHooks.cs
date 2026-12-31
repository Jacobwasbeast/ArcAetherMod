using Arc;
using ArcAether.Cold;
using ArcAether.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(Level))]
public static class BlockUpdatedHooks
{
    [Inject("BlockUpdated", At.Head)]
    public static void Settle(Level self, BlockPos pos, Block block, bool updateObservers, ref CallbackInfo ci)
    {
        if (self is ServerLevel server && AetherWorld.IsAether(server))
            ColdAir.Settle(server, pos);
    }
}
