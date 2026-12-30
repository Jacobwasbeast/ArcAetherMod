using Arc;
using ArcAether.Screens;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;

namespace ArcAether.Hooks;

[Mixin(typeof(UINativeCraftingScene))]
public static class RefiningFuelHooks
{
    [Inject("FindFuel", At.Head)]
    public static void Finding(UINativeCraftingScene self, ref (int first, int second) fuel, ref int burn,
        ref CallbackInfo ci, ref bool result)
    {
        if (self is not RefiningScreen screen)
            return;
        result = screen.FindFuel(out ItemInstance found, out burn);
        if (result)
            fuel = (Item.GetId(found.GetItem()), found.AuxValue);
        ci.Cancel();
    }

    [Inject("ShowSmelt", At.Return)]
    public static void Suggesting(UINativeCraftingScene self, ref CallbackInfo ci) =>
        (self as RefiningScreen)?.SuggestFuel();
}
