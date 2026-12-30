using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Accessories;

internal static class WornHand
{
    internal static void Draw(PlayerRenderer renderer, Player player, bool isRight)
    {
        ItemInstance gloves = WornGloves.Find(player);
        if (!gloves.IsEmpty())
            WornGloves.Prepare(renderer, gloves).Draw(isRight);
        RepulsionField.Find(renderer, player)?.DrawHand(renderer, player, isRight);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }
}
