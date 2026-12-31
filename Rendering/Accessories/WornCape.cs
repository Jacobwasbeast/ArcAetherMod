using System.Collections.Generic;
using ArcAether.Accessories;
using ArcCurios;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Accessories;

internal sealed class WornCape
{
    private static readonly Dictionary<Item, WornCape> s_capes = new();
    private static readonly Dictionary<string, WornCape> s_byName = new();

    private readonly ResourceLocation _texture;

    private WornCape(string name)
    {
        Name = name;
        _texture = AccessoryTexture.Of("capes", name);
    }

    internal string Name { get; }

    internal static void Register()
    {
        foreach (Item item in AetherAccessories.Capes)
        {
            var cape = new WornCape(Item.ItemRegistry.GetKey(item).Path);
            s_capes[item] = cape;
            s_byName[cape.Name] = cape;
        }
    }

    internal static WornCape Find(Player player)
    {
        CurioInventory worn = Curios.Of(player);
        return worn.IsShown(AccessorySlots.Cape)
            ? s_capes.GetValueOrDefault(worn.Get(AccessorySlots.Cape).GetItem())
            : null;
    }

    internal static ResourceLocation FindTexture(string name) => s_byName.GetValueOrDefault(name)?._texture;
}
