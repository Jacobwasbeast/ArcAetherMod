using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Plants.Crops;

namespace ArcAether.Hooks;

[Mixin(typeof(CropBlock))]
public static class CropSoilHooks
{
    [WrapCall("MayPlaceOn", "BlockState::GetBlock")]
    public static bool Checking(BlockState state, ref Block result) =>
        AetherFarmBlock.AnswerAsFarmland(state, ref result);

    [WrapCall("GetGrowthSpeed", "BlockState::GetBlock")]
    public static bool Measuring(BlockState state, ref Block result) =>
        AetherFarmBlock.AnswerAsFarmland(state, ref result);
}
