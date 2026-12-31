using System.Collections.Generic;
using ArcAether.Accessories;
using ArcCurios;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Accessories;

internal sealed class PendantLayer : AccessoryLayer
{
    private const float Inflation = 0.6f;

    private static readonly Dictionary<Item, ResourceLocation> s_textures = new();
    private static readonly WornBox s_chain = new(24, 16, -4.0f, 0.5f, -2.0f, 8, 12, 4, Inflation);

    internal PendantLayer(PlayerRenderer renderer) : base(renderer)
    {
    }

    internal static void Prepare()
    {
        foreach (Item pendant in AetherAccessories.Pendants)
            s_textures[pendant] = AccessoryTexture.Of("pendant", Item.ItemRegistry.GetKey(pendant).Path);
    }

    private protected override void Draw(Player player, float partialTicks, float ageInTicks)
    {
        CurioInventory worn = Curios.Of(player);
        if (!worn.IsShown(CurioSlots.Necklace) ||
            !s_textures.TryGetValue(worn.Get(CurioSlots.Necklace).GetItem(), out ResourceLocation texture))
            return;
        Renderer.BindTexture(texture);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        s_chain.DrawOn(((HumanoidModel)Renderer.GetModel()).Body);
    }
}
