using Arc;
using ArcAether.Building;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(LiquidBlock))]
public static class HolystoneSpringHooks
{
    [Inject("UpdateLiquid", At.Head)]
    public static void Harden(LiquidBlock self, Level level, BlockPos pos, BlockState state, ref CallbackInfo ci,
        ref bool result)
    {
        if (self.Material != Material.Water || level.GetBlockState(pos.Below()).GetBlock() != AetherGround.Quicksoil)
            return;
        for (int i = 0; i < Direction.Values.Count; ++i)
        {
            Direction side = Direction.Values[i];
            if (side == Direction.Down || level.GetBlockState(pos.Relative(side)).GetBlock() != Blocks.MagmaBlock)
                continue;
            level.SetBlockAndUpdate(pos, AetherMasonry.Holystone.DefaultBlockState);
            self.Fizz(level, pos);
            result = true;
            ci.Cancel();
            return;
        }
    }
}
