using System;
using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcAether.Mobs;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Util.Text;

namespace ArcAether.Rendering.Bosses;

internal static class BossBars
{
    private const int Width = 256;
    private const int Height = 16;
    private const int Margin = 4;
    private const int Rise = 2;
    private const int NameRise = 9;
    private const int Top = 12;
    private const int Step = 19;
    private const int Most = 5;
    private const int White = 0xFFFFFF;

    private static readonly Dictionary<string, BossBarLook> s_looks = new();

    internal static void Register()
    {
        Add(DungeonBosses.Slider);
        Add(DungeonBosses.ValkyrieQueen);
        Add(DungeonBosses.SunSpirit);
        HudLayerRegistry.AttachAfter(VanillaHudLayers.BossBars, AetherRegistry.Id("boss_bars"), Draw);
    }

    internal static void Withhold(HUDScene scene)
    {
        int shown = 0;
        foreach (LerpingBossEvent bar in FindBars(scene.PlayerId).Values)
        {
            if (shown >= scene.State.BossBars.Count)
                return;
            if (s_looks.ContainsKey(bar.NameId))
                scene.State.BossBars.RemoveAt(shown);
            else
                shown++;
        }
    }

    internal static string FindTheme(int player)
    {
        foreach (LerpingBossEvent bar in FindBars(player).Values)
        {
            if (bar.GetPercent() > 0.0f && s_looks.TryGetValue(bar.NameId, out BossBarLook look))
                return look.Theme;
        }

        return null;
    }

    private static void Add(MobKind boss) =>
        s_looks.Add(boss.NameKey, new BossBarLook(boss.Id.Path));

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        Dictionary<string, LerpingBossEvent> bars = FindBars(context.PlayerId);
        if (bars.Count == 0)
            return;
        int row = 0;
        foreach (LerpingBossEvent bar in bars.Values)
            if (!s_looks.ContainsKey(bar.NameId))
                row++;
        foreach (LerpingBossEvent bar in bars.Values)
        {
            if (row >= Most)
                return;
            if (s_looks.TryGetValue(bar.NameId, out BossBarLook look))
                DrawBar(context, look, bar, Top + row++ * Step);
        }
    }

    private static void DrawBar(HudDrawContext context, BossBarLook look, LerpingBossEvent bar, int y)
    {
        int width = Math.Min(Width, context.ScaledWidth - Margin * 2);
        int left = (context.ScaledWidth - width) / 2;
        int filled = (int)(bar.GetPercent() * width);
        context.DrawTexture(look.Back, left, y + Rise, width, Height, 0, 0, Width, Height, Width, Height);
        if (filled > 0)
        {
            context.DrawTexture(look.Front, left, y + Rise, filled, Height, 0, 0, filled * Width / width, Height,
                Width, Height);
        }

        context.DrawCenteredTextWithShadow(bar.Name.Length > 0 ? bar.Name : L10N.GetJavaString(bar.NameId),
            context.ScaledWidth / 2, y - NameRise, White);
    }

    private static Dictionary<string, LerpingBossEvent> FindBars(int player) =>
        Minecraft.GetInstance().Gui.GetBossOverlay(player).BossEvents;
}
