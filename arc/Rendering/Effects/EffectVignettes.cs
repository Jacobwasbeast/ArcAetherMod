using Arc.Api.Client.Rendering;
using ArcAether.Accessories;
using ArcAether.Effects;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Network;

namespace ArcAether.Rendering.Effects;

internal static class EffectVignettes
{
    private const float InebriationOpacity = 0.4f;
    private const float InebriationPulse = 0.2f;
    private const float RemedyOpacity = 2.0f / 3.0f;
    private const float FullAlpha = 255.0f;
    private const int AlphaShift = 24;
    private const uint White = 0x00FFFFFF;

    private static readonly ResourceLocation s_inebriation = new(AetherMod.Id, "blur/inebriation_vignette");
    private static readonly ResourceLocation s_repulsion = new(AetherMod.Id, "blur/shield_of_repulsion_vignette");
    private static readonly ResourceLocation s_remedy = new(AetherMod.Id, "blur/remedy_vignette");
    private static readonly int[] s_remedyStarts = new int[GameNetworkManager.MaxLocalPlayers];

    internal static void Register() =>
        HudLayerRegistry.AttachBefore(VanillaHudLayers.Crosshair, AetherRegistry.Id("effect_vignettes"), Draw);

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        MultiplayerLocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null)
            return;
        if (player.GetEffect(AetherEffects.Inebriation) is { } inebriation)
        {
            float beat = (float)(inebriation.Duration % InebriationEffect.HurtInterval) /
                         InebriationEffect.HurtInterval;
            Cover(context, s_inebriation, beat * beat * InebriationPulse + InebriationOpacity);
        }

        DrawRemedy(context, player.GetEffect(AetherEffects.Remedy));
        if (Repulsion.GetFlash(player) is > 0.0f and var flash)
            Cover(context, s_repulsion, flash);
    }

    private static void DrawRemedy(HudDrawContext context, MobEffectInstance remedy)
    {
        ref int start = ref s_remedyStarts[context.PlayerId];
        if (remedy == null)
        {
            start = 0;
            return;
        }

        if (remedy.Duration > start)
            start = remedy.Duration;
        if (start > 0)
            Cover(context, s_remedy, (float)remedy.Duration / start * RemedyOpacity);
    }

    private static void Cover(HudDrawContext context, ResourceLocation texture, float opacity)
    {
        int loaded = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, texture.ShortName);
        context.GetPainter().Image(loaded, 0.0f, 0.0f, context.ScaledWidth, context.ScaledHeight, 0.0f, 0.0f, 1.0f,
            1.0f, (uint)(opacity * FullAlpha) << AlphaShift | White);
    }
}
