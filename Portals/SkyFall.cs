using System.Collections.Generic;
using Arc.Api.Dimension;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Server.Levels;

namespace ArcAether.Portals;

internal static class SkyFall
{
    private static readonly List<Entity> s_fallen = new();

    internal static void Tick(ServerLevel level)
    {
        if (!AetherWorld.IsAether(level))
            return;
        foreach (Entity entity in level.Entities)
        {
            if (entity.Y <= 0.0 && !entity.Removed && !entity.IsPassenger() && BelongsToPlayer(entity))
                s_fallen.Add(entity);
        }

        if (s_fallen.Count == 0)
            return;
        ServerLevel overworld = ArcDimensions.GetWorld(DimensionType.Overworld);
        foreach (Entity entity in s_fallen)
            Drop(overworld, entity);
        s_fallen.Clear();
    }

    private static void Drop(ServerLevel overworld, Entity entity)
    {
        Entity landed = ArcDimensions.Teleport(entity, overworld, new TeleportTarget(entity.X,
            Level.MaxBuildHeight - entity.BbHeight, entity.Z, entity.Xd, entity.Yd, entity.Zd, entity.YRot,
            entity.XRot));
        if (landed != null)
            landed.PortalCooldown = landed.GetDimensionChangingDelay();
    }

    private static bool BelongsToPlayer(Entity entity) => entity switch
    {
        Player => true,
        ItemEntity item => item.Thrower.Length != 0 || item.Owner.Length != 0,
        ThrowableProjectile thrown => thrown.GetOwner() is Player,
        Arrow arrow => arrow.Owner is Player,
        AbstractHorse horse => horse.IsSaddled() || horse.IsVehicle(),
        Pig pig => pig.HasSaddle() || pig.IsVehicle(),
        _ => entity.IsVehicle()
    };
}
