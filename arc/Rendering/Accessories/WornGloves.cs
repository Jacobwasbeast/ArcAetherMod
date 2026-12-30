using System.Collections.Generic;
using ArcAether.Accessories;
using ArcCurios;
using ConsolesForever.Client.Models.Players;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Accessories;

internal static class WornGloves
{
    private const float MostColour = 255.0f;

    private static readonly Dictionary<Item, ResourceLocation> s_textures = new();

    internal static void Register()
    {
        for (int index = 0; index < GloveKind.All.Length; ++index)
            s_textures[AetherAccessories.Gloves[index]] = AccessoryTexture.Of("gloves",
                GloveKind.All[index].Name.Replace("golden", "gold") + "_gloves");
    }

    internal static ItemInstance Find(Player player)
    {
        CurioInventory worn = Curios.Of(player);
        ItemInstance gloves = worn.Get(CurioSlots.Hands);
        return gloves.GetItem() is GlovesItem && worn.IsShown(CurioSlots.Hands) ? gloves : ItemInstance.Empty;
    }

    internal static GlovePair Prepare(PlayerRenderer renderer, ItemInstance gloves)
    {
        var wearer = (PlayerModel)renderer.GetModel();
        GlovePair pair = wearer.SlimArms ? GlovePair.Slim : GlovePair.Wide;
        pair.Wearer = wearer;
        renderer.BindTexture(s_textures[gloves.GetItem()]);
        int colour = ((GlovesItem)gloves.GetItem()).IsDyeable ? GlovesItem.GetColour(gloves) : 0xFFFFFF;
        GlStateManager.Color4f((colour >> 16 & 255) / MostColour, (colour >> 8 & 255) / MostColour,
            (colour & 255) / MostColour, 1.0f);
        return pair;
    }
}
