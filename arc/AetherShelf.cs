using System;
using System.Collections.Generic;
using Arc.Api.ItemGroups;
using ConsolesForever.Items;

namespace ArcAether;

internal sealed class AetherShelf
{
    private readonly string _name;
    private readonly List<Item> _items = new();

    internal AetherShelf(string name) => _name = name;

    internal void Add(Item item) => _items.Add(item);

    internal void Register(Func<ItemInstance> icon)
    {
        ArcItemGroupBuilder.Create(AetherRegistry.Id(_name)).Icon(icon)
            .AppendItems(stacks =>
            {
                foreach (Item item in _items)
                    stacks.Add(new ItemInstance(item));
            }).Build();
    }
}
