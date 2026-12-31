using System;
using System.Collections.Generic;
using Arc.Api.ItemGroups;
using ConsolesForever.Items;

namespace ArcAether;

internal sealed class AetherShelf
{
    private readonly string _name;
    private readonly List<ItemInstance> _stacks = new();

    internal AetherShelf(string name) => _name = name;

    internal void Add(Item item) => Add(new ItemInstance(item));

    internal void Add(ItemInstance stack) => _stacks.Add(stack);

    internal void Register(Func<ItemInstance> icon)
    {
        ArcItemGroupBuilder.Create(AetherRegistry.Id(_name)).Icon(icon)
            .AppendItems(stacks =>
            {
                foreach (ItemInstance stack in _stacks)
                    stacks.Add(stack.Copy());
            }).Build();
    }
}
