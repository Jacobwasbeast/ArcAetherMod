using Arc;
using ArcAether.Tools;
using ConsolesForever.Blocks.States;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Hooks;

[Mixin(typeof(Player))]
public static class MiningSpeedHooks
{
    [Inject("GetDestroySpeed", At.Return)]
    public static void Digging(Player self, BlockState state, ref CallbackInfo ci, ref float result)
    {
        ItemInstance tool = self.GetMainHandItem();
        if (!tool.IsEmpty())
            result = AetherTools.AbilityOf(tool).ChangeSpeed(tool, ForeignTools.Slow(tool, state, result));
    }
}
