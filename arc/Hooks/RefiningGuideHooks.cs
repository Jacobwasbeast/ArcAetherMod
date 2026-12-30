using Arc;
using ArcAether.Machines;
using ArcAether.Screens;
using ConsolesForever.Client.Gui.Scenes;

namespace ArcAether.Hooks;

[Mixin(typeof(UICraftingGuide))]
public static class RefiningGuideHooks
{
    [Inject("BuildSmeltingEntries", At.Head)]
    public static void Listing(UICraftingGuide self, ref CallbackInfo ci)
    {
        if (RefiningGuide.Find(self.SmeltingType) is not { } kind)
            return;
        self.Entries.Clear();
        RefiningGuide.AddEntries(kind, self.Entries);
        ci.Cancel();
    }

    [Inject("UpdateCounts", At.Head)]
    public static void Counting(UICraftingGuide self, ref CallbackInfo ci)
    {
        if (RefiningGuide.Find(self.SmeltingType) is { } kind)
            self.FuelCount = RefiningGuide.CountFuel(kind, self);
    }
}
