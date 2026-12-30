using Arc;
using ArcAether.Rendering;
using ArcAether.Rendering.Furniture;
using ArcAether.Rendering.Projectiles;

namespace ArcAether;

public sealed class AetherClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        BlockLayers.Register();
        WallIcons.Register();
        FurnitureRendering.Register();
        ProjectileRendering.Register();
        PulledItems.Register();
    }
}
