using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(Bush))]
public static class BushSoilHooks
{
    [Inject("MayPlaceOn", At.Return)]
    public static void Checking(Bush self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref bool result)
    {
        Block block = state.GetBlock();
        result |= block is AetherGrassBlock || block == AetherGround.Dirt;
    }
}
