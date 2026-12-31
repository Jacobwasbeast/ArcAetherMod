using System.Collections.Generic;
using Arc;
using ArcAether.Boats;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcAether.Hooks;

[Mixin(typeof(HopperBlockEntity))]
public static class HopperBoatHooks
{
    private const double Reach = 0.5;

    [Inject("GetContainerAt", At.Return)]
    public static void FindBoat(Level level, double x, double y, double z, ref CallbackInfo ci,
        ref IContainer result)
    {
        if (result != null)
            return;
        List<Entity> boats = level.GetEntitiesOfClass(typeof(Boat),
            AABB.NewTemp(x - Reach, y - Reach, z - Reach, x + Reach, y + Reach, z + Reach));
        foreach (Entity boat in boats)
        {
            if (!SkyrootBoats.HasChest(boat))
                continue;
            result = SkyrootBoats.GetChest((Boat)boat);
            return;
        }
    }
}
