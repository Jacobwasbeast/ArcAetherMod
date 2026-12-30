using Arc;
using ArcAether.Rendering;
using ArcAether.Rendering.Furniture;

namespace ArcAether;

public sealed class AetherClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        BlockLayers.Register();
        WallIcons.Register();
        FurnitureRendering.Register();
    }
}
