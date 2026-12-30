using ArcAether.LifeShards;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.LifeShards;

internal static class SilverHearts
{
    internal const int RowHeight = 10;

    private const int BarWidth = 182;
    private const int HeartStep = 8;
    private const float HeartSize = 9.0f;

    private static readonly HeartSprites s_normal = new("shard");
    private static readonly HeartSprites s_poisoned = new("shard_poisoned");
    private static readonly HeartSprites s_withered = new("shard_withered");

    internal static bool AreShown(HudState state) => state.Health && CountHearts() > 0;

    internal static float FindTop(HudState state, float top) =>
        top - HudStatusBars.HeartsDrop - RowHeight - (state.Absorption > 0 ? RowHeight : 0);

    internal static void Draw(HudPainter hud, MenuPainter painter, HudState state, float width, float top,
        uint colour)
    {
        int hearts = CountHearts();
        float left = (int)(width / 2.0f) - BarWidth / 2;
        float y = FindTop(state, top);
        HeartSprites sprites = state.Withered ? s_withered : state.Poisoned ? s_poisoned : s_normal;
        Player player = Minecraft.GetInstance().Player;
        int health = Mth.Ceil(player.GetHealth() - player.GetMaxHealth()) + hearts * ExtraHealth.HealthPerShard;
        for (int index = 0; index < hearts; ++index)
        {
            float x = left + index * HeartStep;
            hud.DrawHeart(painter, x, y, 0, 1.0f, (colour >> 24) / 255.0f);
            int fill = health - index * ExtraHealth.HealthPerShard;
            if (fill <= 0)
                continue;
            ResourceLocation sprite = sprites.Get(fill == 1, state.HealthHighlight);
            painter.Image(Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, sprite.ShortName), x, y,
                x + HeartSize, y + HeartSize, 0.0f, 0.0f, 1.0f, 1.0f, colour);
        }
    }

    private static int CountHearts() =>
        Minecraft.GetInstance().Player is { } player ? ExtraHealth.CountShards(player) : 0;
}
