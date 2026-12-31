using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;

namespace ArcAether.Cold;

internal static class ColdRules
{
    private static readonly Tag<Block> s_flammable = TagRegistry.Block(AetherRegistry.Id("allowed_flammables"));
    private static readonly Dictionary<Item, Tag<Block>> s_items = new();
    private static readonly Dictionary<Block, Tag<Block>> s_blocks = new();
    private static readonly Dictionary<Block, Func<BlockState, BlockState>> s_changes = new();

    internal static void Register()
    {
        s_items.Add(Items.FlintAndSteel, s_flammable);
        s_items.Add(Items.FireCharge, s_flammable);
        s_items.Add(Item.ByBlock(Blocks.Torch), null);
        s_items.Add(Item.ByBlock(Blocks.Lantern), null);
        s_blocks.Add(Blocks.Fire, s_flammable);
        s_blocks.Add(Blocks.Torch, null);
        s_blocks.Add(Blocks.Lantern, null);
        s_changes.Add(Blocks.Lava, _ => AetherMasonry.Aerogel.DefaultBlockState);
        s_changes.Add(Blocks.FlowingLava, _ => AetherMasonry.Aerogel.DefaultBlockState);
        s_changes.Add(Blocks.Campfire, state => state.SetValue(CampfireBlock.Lit, false));
        s_changes.Add(Blocks.JackOLantern, state => Blocks.CarvedPumpkin.DefaultBlockState
            .SetValue(HorizontalDirectionalBlock.FacingProperty,
                state.GetTypedBoxed(HorizontalDirectionalBlock.FacingProperty).Value));
    }

    internal static bool IsBanned(Item item, BlockState clicked) =>
        s_items.TryGetValue(item, out Tag<Block> exempt) && !Exempts(exempt, clicked);

    internal static bool IsBanned(Block block, BlockState below) =>
        s_blocks.TryGetValue(block, out Tag<Block> exempt) && !Exempts(exempt, below);

    internal static BlockState Change(BlockState state) =>
        s_changes.TryGetValue(state.GetBlock(), out Func<BlockState, BlockState> change) ? change(state) : state;

    private static bool Exempts(Tag<Block> exempt, BlockState state) =>
        exempt != null && exempt.Contains(state.GetBlock());
}
