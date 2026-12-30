using Arc;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items.Materials;

namespace ArcAether.Hooks;

[Mixin(typeof(SeedItem))]
public static class SeedSoilHooks
{
    [WrapCall("UseOn", "BlockState::GetBlock")]
    public static bool Planting(BlockState state, ref Block result) =>
        AetherFarmBlock.AnswerAsFarmland(state, ref result);
}
