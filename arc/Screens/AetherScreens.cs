using Arc.Api.Client.Screen;
using ArcAether.Lore;
using ArcAether.Machines;
using ConsolesForever.Client.Players;

namespace ArcAether.Screens;

internal static class AetherScreens
{
    internal static void Register()
    {
        Register(RefiningKind.Altar);
        Register(RefiningKind.Freezer);
        ScreenRegistry.Register(Incubator.MenuType,
            (menu, inventory, title) => new IncubatorScreen(menu, inventory, title));
        ScreenRegistry.Register(BookOfLore.MenuType,
            (menu, inventory, title) => new LoreScreen(menu, inventory, title));
        SunAltarScene.Register();
        QueenTalkScene.Register();
    }

    private static void Register(RefiningKind kind) => ScreenRegistry.Register(kind.MenuType,
        (menu, inventory, title) =>
            new RefiningScreen(menu, inventory, title, ((LocalPlayer)inventory.Player).UserIndex));
}
