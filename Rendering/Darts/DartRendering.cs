using Arc.Api.Client.Rendering;
using ArcAether.Darts;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Darts;

internal static class DartRendering
{
    internal static void Register()
    {
        foreach (DartKind kind in DartKind.All)
            AddRenderer(kind);
        AddRenderer(DartKind.Needle);
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((type, renderer, helper) =>
        {
            if (!EntityType.ETYPEDerivedFrom(EntityType.Player, type))
                return;
            for (int i = 0; i < DartKind.All.Length; ++i)
                helper.Register(new StuckDartLayer(renderer, DartKind.All[i], i + 1));
        });
    }

    private static void AddRenderer(DartKind kind) => EntityRendererRegistry.Instance.Register(kind.Type,
        (dispatcher, context) => new DartRenderer(dispatcher, kind));
}
