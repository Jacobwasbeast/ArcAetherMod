using ConsolesForever.Client.Gui.Scenes;

namespace ArcAether.Screens;

internal static class ScreenLayers
{
    internal static UILayer Find(int player)
    {
        ConsoleUIController controller = ConsoleUIController.Instance;
        return controller.Groups[(int)controller.GetGroup(player)].Layers[(int)UILayerId.Scene];
    }
}
