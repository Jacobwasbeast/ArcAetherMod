using Arc;
using Arc.Api.Client.Rendering;
using ArcAether.Floating;
using ArcAether.Rendering;
using ArcAether.Rendering.Furniture;
using ConsolesForever.Client.Renderer.Entities;

namespace ArcAether;

public sealed class AetherClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        BlockLayers.Register();
        WallIcons.Register();
        FurnitureRendering.Register();
        EntityRendererRegistry.Instance.Register(FloatingBlocks.Type,
            (dispatcher, context) => new FallingBlockRenderer(dispatcher));
    }
}
