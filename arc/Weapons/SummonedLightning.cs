using System;
using System.Collections.Generic;
using ConsolesForever.Entities;

namespace ArcAether.Weapons;

internal static class SummonedLightning
{
    internal static LightningBolt Strike(Entity place, Entity summoner)
    {
        var bolt = new LightningBolt(place.Level, place.X, place.Y, place.Z, false);
        if (summoner != null)
            Spare(bolt.HitEntities, summoner);
        place.Level.AddGlobalEntity(bolt);
        return bolt;
    }

    private static void Spare(List<int> struck, Entity summoner)
    {
        struck.Add(summoner.Id);
        if (summoner.GetVehicle() is { } ride)
            struck.Add(ride.Id);
        foreach (WeakReference<Entity> seat in summoner.GetPassengers())
            if (seat.TryGetTarget(out Entity rider))
                struck.Add(rider.Id);
    }
}
