using System;
using Arc.Api.Client.Item;
using ArcAether.Dungeons;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcAether.Rendering.Dungeons;

internal static class LootOrigins
{
    private const int FirstLine = 1;

    internal static void Register() => ItemTooltipCallback.Event.Register((stack, context, lines) =>
    {
        if (!IsCreativeMenuOpen())
            return;
        int line = Math.Min(FirstLine, lines.Count);
        foreach (DungeonKind kind in DungeonKind.All)
        {
            if (kind.Yields(stack.GetItem()))
                lines.Insert(line++, new HtmlString(kind.Title, kind.TitleColour, false, false, 0));
        }
    });

    private static bool IsCreativeMenuOpen()
    {
        MultiplayerLocalPlayer[] players = Minecraft.GetInstance().LocalPlayers;
        for (int i = 0; i < players.Length; ++i)
        {
            if (players[i] != null && ConsoleUIController.Instance.IsSceneInStack(i, UISceneId.CreativeMenu))
                return true;
        }

        return false;
    }
}
