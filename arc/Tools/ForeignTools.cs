using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;

namespace ArcAether.Tools;

internal static class ForeignTools
{
    private const float MostSpeed = 1.0f;

    private static readonly Tag<Block> s_likeVanilla = TagRegistry.Block(AetherRegistry.Id("treated_as_vanilla_block"));
    private static readonly Tag<Block> s_likeAether = TagRegistry.Block(AetherRegistry.Id("treated_as_aether_block"));
    private static readonly Tag<Item> s_likeAetherItem = TagRegistry.Item(AetherRegistry.Id("treated_as_aether_item"));

    internal static float Slow(ItemInstance tool, BlockState state, float speed) =>
        speed > MostSpeed && IsAether(state.GetBlock()) && !IsAether(tool.GetItem()) ? MostSpeed : speed;

    private static bool IsAether(Block block) =>
        (AetherRegistry.Owns(block) || s_likeAether.Contains(block)) && !s_likeVanilla.Contains(block);

    private static bool IsAether(Item item) => AetherRegistry.Owns(item) || s_likeAetherItem.Contains(item);
}
