using System;
using Arc.Api.Dimension;
using ArcAether.Sounds;
using ArcAether.Terrain;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcAether.Portals;

internal static class PortalTrip
{
    private const double BorderMargin = 32.0;
    private const int ChunksAround = 2;

    internal static void Send(ServerLevel origin, Entity entity, BlockPos entrance)
    {
        ServerLevel level = ArcDimensions.GetWorld(AetherWorld.IsAether(origin)
            ? DimensionType.Overworld
            : AetherWorld.Aether);
        BlockState portal = origin.GetBlockState(entrance);
        if (level == null || portal.GetBlock() != AetherPortals.Portal)
            return;
        var shape = new PortalShape(origin, entrance, portal.GetValue(PortalBlock.Axis));
        PortalSpot spot = PortalSpot.Of(shape, entity);
        double x = entity.X;
        double z = entity.Z;
        level.ClampWithinLevelBounds(ref x, ref z, BorderMargin);
        PortalShape exit = FindOrBuild(level, new BlockPos((int)Math.Floor(x), (int)Math.Floor(entity.Y),
            (int)Math.Floor(z)), shape.Axis);
        Vec3 place = spot.PlaceIn(exit, entity);
        Entity arrived = ArcDimensions.Teleport(entity, level,
            new TeleportTarget(place.X, place.Y, place.Z, entity.YRot + spot.GetTurn(exit), entity.XRot));
        if (arrived == null)
            return;
        arrived.PortalCooldown = arrived.GetDimensionChangingDelay();
        if (arrived is ServerPlayer player)
            AetherSounds.PlayTo(player, AetherPortals.Travel);
    }

    private static PortalShape FindOrBuild(ServerLevel level, BlockPos wanted, DirectionAxis axis)
    {
        PortalSites sites = PortalSites.Get(level);
        BlockPos? known = sites.FindNearest(level, wanted);
        BlockPos portal = known ?? PortalFrame.Build(level, wanted, axis);
        if (known == null)
            sites.Add(portal);
        for (int x = -ChunksAround; x <= ChunksAround; ++x)
        for (int z = -ChunksAround; z <= ChunksAround; ++z)
            level.GetChunkSource().Create((portal.X >> 4) + x, (portal.Z >> 4) + z);
        return new PortalShape(level, portal, level.GetBlockState(portal).GetValue(PortalBlock.Axis));
    }
}
