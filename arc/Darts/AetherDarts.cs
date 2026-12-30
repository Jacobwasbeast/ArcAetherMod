using Arc.Api.Event.Lifecycle;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcAether.Darts;

internal static class AetherDarts
{
    internal static void Register()
    {
        foreach (DartKind kind in DartKind.All)
        {
            kind.Register();
            DispenserBlock.DispenserRegistry.Add(kind.Item, new DartDispensing(kind));
        }

        DartKind.Needle.RegisterItemless(DartKind.Poison);
        ServerTickEvents.EndWorldTick.Register(LoosenDarts);
    }

    private static void LoosenDarts(ServerLevel level)
    {
        for (int i = 0; i < level.Players.Count; ++i)
            foreach (DartKind kind in DartKind.All)
                kind.Stuck.Tick(level.Players[i]);
    }
}
