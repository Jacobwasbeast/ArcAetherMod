using Arc.Api.Client.Rendering;
using ArcAether.Parachutes;

namespace ArcAether.Rendering.Parachutes;

internal static class ParachuteRendering
{
    internal static void Register()
    {
        Register(ParachuteKind.Cold);
        Register(ParachuteKind.Golden);
    }

    private static void Register(ParachuteKind kind) => EntityRendererRegistry.Instance.Register(kind.Type,
        (dispatcher, context) => new ParachuteRenderer(dispatcher, kind));
}
