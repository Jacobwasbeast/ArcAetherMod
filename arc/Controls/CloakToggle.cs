using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.KeyBindings;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcAether.Accessories;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;

namespace ArcAether.Controls;

internal static class CloakToggle
{
    private const string Category = "key.aether.category";
    private const string Name = "key.aether.invisibility_toggle.desc";
    private const int ScancodeV = 25;
    private const int DPadDown = 8;

    private static KeyBinding s_toggle;

    internal static void Register()
    {
        s_toggle = KeyBindingHelper.RegisterKeyBinding(new KeyBinding(Name, ScancodeV, DPadDown, Category));
        TouchButtonRegistry.Register(
            new TouchButton(AetherRegistry.Id("textures/item/accessories/invisibility_cloak.png"), Send)
            {
                Id = AetherRegistry.Id("invisibility_toggle"), TranslationKey = Name, IsShown = InvisibilityCloak.IsWorn
            });
        ClientTickEvents.EndClientTick.Register(Tick);
    }

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < game.LocalPlayers.Length; ++pad)
        {
            bool isPressed = false;
            while (s_toggle.WasPressed(pad))
                isPressed = true;
            LocalPlayer player = game.LocalPlayers[pad];
            if (isPressed && player != null && InvisibilityCloak.IsWorn(player) &&
                !ConsoleUIController.Instance.GetMenuDisplayed(pad))
                Send(player);
        }
    }

    private static void Send(LocalPlayer player) => ClientPlayNetworking.Send(player.PacketListener,
        InvisibilityCloak.ToggleChannel, PacketByteBufs.Create());
}
