using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;

namespace ArcAether.Portals;

internal static class PortalWaits
{
    private const int PlayerTicks = 80;
    private const int InvulnerableTicks = 1;
    private const int CoolingRate = 4;

    private static readonly Dictionary<Entity, PortalWait> s_waits = new();
    private static readonly List<Entity> s_entities = new();

    internal static void Touch(Entity entity, BlockPos pos)
    {
        if (entity.PortalCooldown > 0)
        {
            entity.PortalCooldown = entity.GetDimensionChangingDelay();
            return;
        }

        s_waits.TryGetValue(entity, out PortalWait wait);
        s_waits[entity] = new PortalWait(wait.Ticks, true, pos);
    }

    internal static void Tick(ServerLevel level)
    {
        if (s_waits.Count == 0)
            return;
        s_entities.Clear();
        foreach (Entity entity in s_waits.Keys)
        {
            if (entity.Level == level || entity.Removed)
                s_entities.Add(entity);
        }

        foreach (Entity entity in s_entities)
            Advance(level, entity);
        s_entities.Clear();
    }

    private static void Advance(ServerLevel level, Entity entity)
    {
        PortalWait wait = s_waits[entity];
        int ticks = wait.IsInside ? wait.Ticks + 1 : wait.Ticks - CoolingRate;
        bool isReady = wait.IsInside && ticks > GetTicks(entity);
        if (entity.Removed || ticks <= 0 || isReady)
            s_waits.Remove(entity);
        else
            s_waits[entity] = new PortalWait(ticks, false, wait.Entrance);
        if (isReady && !entity.Removed)
            PortalTrip.Send(level, entity, wait.Entrance);
    }

    private static int GetTicks(Entity entity)
    {
        if (entity is not Player player)
            return 0;
        return player.Abilities.Invulnerable ? InvulnerableTicks : PlayerTicks;
    }
}
