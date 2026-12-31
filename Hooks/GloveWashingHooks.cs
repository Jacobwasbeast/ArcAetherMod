using Arc;
using ArcAether.Accessories;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(CauldronBlock))]
public static class GloveWashingHooks
{
    [Inject("Use", At.Head)]
    public static void Dipping(CauldronBlock self, Level level, BlockPos pos, BlockState state, Player player,
        InteractionHand hand, Direction face, float x, float y, float z, bool isClient,
        ref CallbackInfo ci, ref bool result)
    {
        if (isClient || !GloveWashing.Dip(self, level, pos, state, player.GetItemInHand(hand)))
            return;
        result = true;
        ci.Cancel();
    }
}
