using Arc;
using ArcAether.Rendering.Boats;
using ArcAether.Boats;
using ConsolesForever.Client.Renderer.Entities.Vehicles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcAether.Hooks;

[Mixin(typeof(BoatRenderer))]
public static class BoatDrawingHooks
{
    [Inject("GetTextureLocation", At.Head)]
    public static void FindArt(BoatRenderer self, Entity entity, ref CallbackInfo ci, ref ResourceLocation result)
    {
        if (SkyrootBoats.Of((Boat)entity) is null)
            return;
        result = BoatDrawing.HullArt;
        ci.Cancel();
    }

    [Inject("Render", At.Return)]
    public static void DrawChest(BoatRenderer self, Entity entity, double x, double y, double z, float yaw,
        float partialTick, ref CallbackInfo ci)
    {
        if (SkyrootBoats.Of((Boat)entity) is { HasChest: true })
            BoatDrawing.DrawChest(self, entity, x, y, z, yaw, partialTick);
    }
}
