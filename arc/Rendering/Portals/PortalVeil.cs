using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Particles;
using Arc.Api.Client.Rendering;
using ArcAether.Portals;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Blocks;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Network;

namespace ArcAether.Rendering.Portals;

internal static class PortalVeil
{
    private const float Rise = 0.0125f;
    private const float Fall = 0.05f;
    private const float FaintOpacity = 0.2f;
    private const float FullAlpha = 255.0f;
    private const int AlphaShift = 24;
    private const uint White = 0x00FFFFFF;

    private static readonly float[] s_now = new float[GameNetworkManager.MaxLocalPlayers];
    private static readonly float[] s_before = new float[s_now.Length];

    internal static void Register()
    {
        ParticleFactoryRegistry.Instance.Register(AetherPortals.Speck, new PortalSpeckProvider());
        ClientTickEvents.EndClientTick.Register(Tick);
        HudLayerRegistry.AttachBefore(VanillaHudLayers.Crosshair, AetherRegistry.Id("portal_veil"), Draw);
    }

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < s_now.Length; ++pad)
        {
            LocalPlayer player = game.LocalPlayers[pad];
            float veil = s_now[pad];
            s_before[pad] = veil;
            bool isInside = player is { Level: not null, PortalCooldown: <= 0 } &&
                            AetherPortals.IsTouching(player.Level, player.BoundingBox);
            if (isInside && veil == 0.0f)
                game.SoundEngine.PlayUI(AetherPortals.Trigger, 0.25f, player.Random.NextFloat() * 0.4f + 0.8f);
            s_now[pad] = Math.Clamp(isInside ? veil + Rise : veil - Fall, 0.0f, 1.0f);
        }
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        float before = s_before[context.PlayerId];
        float veil = before + (s_now[context.PlayerId] - before) * tickDelta;
        if (veil <= 0.0f)
            return;
        if (veil < 1.0f)
        {
            veil *= veil;
            veil = veil * veil * (1.0f - FaintOpacity) + FaintOpacity;
        }

        TextureAtlasSprite sprite = BlockIcons.Get(AetherPortals.Portal).GetTexture(Direction.UP);
        int atlas = Minecraft.GetInstance().Textures.LoadTexture(Textures.BlocksLocation.GetTexture());
        context.GetPainter().Image(atlas, 0.0f, 0.0f, context.ScaledWidth, context.ScaledHeight, sprite.GetU0(false),
            sprite.GetV0(false), sprite.GetU1(false), sprite.GetV1(false),
            (uint)(veil * FullAlpha) << AlphaShift | White);
    }
}
