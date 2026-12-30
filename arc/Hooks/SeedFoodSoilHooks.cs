using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items.Food;

namespace ArcAether.Hooks;

[Mixin(typeof(SeedFoodItem))]
public static class SeedFoodSoilHooks
{
    [WrapCall("UseOn", "BlockState::GetBlock")]
    public static bool Planting(BlockState state, ref Block result) =>
        AetherFarmBlock.AnswerAsFarmland(state, ref result);
}
