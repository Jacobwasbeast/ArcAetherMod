using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Tools;

internal class ToolAbility
{
    internal static ToolAbility None { get; } = new();

    internal virtual bool DoublesDrops => false;

    internal virtual Rarity GetRarity(ItemInstance stack) => stack.IsEnchanted() ? Rarity.Rare : Rarity.Common;

    internal virtual float ChangeSpeed(ItemInstance stack, float speed) => speed;

    internal virtual bool UseOn(Player player, Level level, BlockPos pos, InteractionHand hand, bool simulate) =>
        false;

    internal virtual void AfterBreaking(Level level, Player player, BlockPos pos, BlockState state)
    {
    }

    internal virtual void AddModifiers(Dictionary<AttributeId, AttributeModifier> modifiers)
    {
    }
}
