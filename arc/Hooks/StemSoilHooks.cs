using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Plants.Crops;

namespace ArcAether.Hooks;

[Mixin(typeof(StemBlock))]
public static class StemSoilHooks
{
    [WrapCall("MayPlaceOn", "BlockState::GetBlock")]
    public static bool Checking(BlockState state, ref Block result) =>
        AetherFarmBlock.AnswerAsFarmland(state, ref result);
}
