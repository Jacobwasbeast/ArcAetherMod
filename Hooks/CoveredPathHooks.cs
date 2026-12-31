using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(GrassPathBlock))]
public static class CoveredPathHooks
{
    [WrapCall("UpdateBlockState", "Level::SetBlockAndUpdate", ExpectedMatches = 1)]
    public static bool Reverting(Level level, ref BlockPos pos, ref BlockState state, ref bool result)
    {
        if (level.GetBlock(pos) is AetherPathBlock)
            state = AetherGround.Dirt.DefaultBlockState;
        return true;
    }
}
