using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(FarmBlock))]
public static class TrampledFarmHooks
{
    [WrapCall("TurnToDirt", "Level::SetBlockAndUpdate", ExpectedMatches = 1)]
    public static bool Reverting(Level level, ref BlockPos pos, ref BlockState state, ref bool result)
    {
        if (level.GetBlock(pos) is AetherFarmBlock)
            state = AetherGround.Dirt.DefaultBlockState;
        return true;
    }
}
