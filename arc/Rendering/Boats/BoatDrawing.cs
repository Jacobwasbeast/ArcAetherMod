using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Entities.Vehicles;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Boats;

internal static class BoatDrawing
{
    private const float ModelTurn = 90.0f;

    private static readonly ResourceLocation s_chestArt =
        new(AetherMod.Id, "entity/miscellaneous/chest_boat/skyroot");
    private static readonly BoatChestModel s_chest = new();

    internal static ResourceLocation HullArt { get; } = new(AetherMod.Id, "entity/miscellaneous/boat/skyroot");

    internal static void DrawChest(BoatRenderer renderer, Entity boat, double x, double y, double z, float yaw,
        float partialTick)
    {
        Minecraft.GetInstance().Textures.BindTexture(s_chestArt);
        GlStateManager.PushMatrix();
        renderer.SetupTranslation(x, y, z);
        renderer.SetupRotation(boat, yaw, partialTick);
        GlStateManager.Rotatef(ModelTurn, 0.0f, 1.0f, 0.0f);
        s_chest.Draw();
        GlStateManager.PopMatrix();
    }
}
