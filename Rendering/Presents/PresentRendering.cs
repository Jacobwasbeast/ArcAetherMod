using Arc.Api.Client.Rendering;
using ArcAether.Presents;

namespace ArcAether.Rendering.Presents;

internal static class PresentRendering
{
    internal static void Register() => EntityRendererRegistry.Instance.Register(AetherPresents.TntType,
        (dispatcher, context) => new TntPresentRenderer(dispatcher));
}
