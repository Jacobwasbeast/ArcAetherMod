using Arc.Api.Client.Rendering;
using ArcAether.Mobs.Moas;
using ConsolesForever.Client;
using ConsolesForever.Core;

namespace ArcAether.Rendering.Mobs;

internal static class MoaJumps
{
    private const int Top = 18;
    private const int Step = 8;
    private const int Width = 9;
    private const int Height = 11;

    private static readonly ResourceLocation s_left = new(AetherMod.Id, "gui/sprites/hud/jumps");
    private static readonly ResourceLocation s_used = new(AetherMod.Id, "gui/sprites/hud/jumps_background");

    internal static void Draw(HudDrawContext context, float tickDelta)
    {
        if (Minecraft.GetInstance().LocalPlayers[context.PlayerId]?.GetVehicle() is not Moa moa)
            return;
        int most = moa.Breed.Jumps;
        int x = (context.ScaledWidth - most * Step) / 2;
        for (int jump = 0; jump < most; ++jump)
            context.DrawTexture(jump < moa.Jumps ? s_left : s_used, x + jump * Step, Top, Width, Height);
    }
}
