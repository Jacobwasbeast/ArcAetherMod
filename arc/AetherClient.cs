using Arc;
using ArcAether.Rendering;

namespace ArcAether;

public sealed class AetherClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        BlockLayers.Register();
        WallIcons.Register();
    }
}
