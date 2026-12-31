using Arc.Api.Client.Rendering;
using ArcAether.Accessories;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Accessories;

internal static class AccessoryRendering
{
    private const int White = 0xFFFFFF;

    internal static void Register()
    {
        WornGloves.Register();
        PendantLayer.Prepare();
        WornCape.Register();
        Item leather = AetherAccessories.Gloves.Find(gloves => gloves.IsDyeable);
        ColorProviderRegistry.Item.Register((stack, tint) => tint == 0 ? GlovesItem.GetColour(stack) : White, leather);
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((type, renderer, helper) =>
        {
            if (renderer is not PlayerRenderer player)
                return;
            helper.Register(new GlovesLayer(player));
            helper.Register(new PendantLayer(player));
            helper.Register(new RepulsionLayer(player));
        });
    }
}
