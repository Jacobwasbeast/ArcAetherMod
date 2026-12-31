using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Accessories;

internal sealed class GlovesLayer : AccessoryLayer
{
    internal GlovesLayer(PlayerRenderer renderer) : base(renderer)
    {
    }

    private protected override void Draw(Player player, float partialTicks, float ageInTicks)
    {
        ItemInstance gloves = WornGloves.Find(player);
        if (gloves.IsEmpty())
            return;
        GlovePair pair = WornGloves.Prepare(Renderer, gloves);
        pair.Draw(true);
        pair.Draw(false);
        if (gloves.IsEnchanted())
            AbstractArmorLayer.RenderFoil(Renderer, player, pair, 0.0f, 0.0f, partialTicks, ageInTicks, 0.0f, 0.0f,
                WornBox.Pixel, true);
    }
}
