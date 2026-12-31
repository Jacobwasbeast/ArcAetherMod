using ConsolesForever.Entities;
using ConsolesForever.Server.Players;

namespace ArcAether.Mobs.Mounts;

internal static class Pilots
{
    internal static void KeepAloft(LivingEntity rider)
    {
        if (rider is not ServerPlayer { Connection: not null } pilot)
            return;
        pilot.Connection.AboveGroundTickCount = 0;
        pilot.Connection.AboveGroundVehicleTickCount = 0;
    }
}
