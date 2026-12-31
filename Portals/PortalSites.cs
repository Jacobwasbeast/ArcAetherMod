using System.Collections.Generic;
using Arc.Api.Saving;
using Arc.Api.World;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcAether.Portals;

public sealed class PortalSites : VersionedSavedData
{
    private const string OverworldName = "aether_portals_overworld";
    private const string AetherName = "aether_portals_aether";
    private const string SitesTag = "sites";
    private const int Coordinates = 3;
    private const int Reach = 128;

    private readonly List<BlockPos> _sites = new();

    private PortalSites(string id) : base(id)
    {
    }

    protected override int Version => 1;

    internal static PortalSites Get(ServerLevel level) =>
        PersistentStateManager.GetOrCreate(level,
        AetherWorld.IsAether(level) ? AetherName : OverworldName, id => new PortalSites(id));

    internal void Add(BlockPos pos)
    {
        if (_sites.Contains(pos))
            return;
        _sites.Add(pos);
        SetDirty();
    }

    internal BlockPos? FindNearest(Level level, BlockPos wanted)
    {
        while (GetNearest(wanted) is >= 0 and var nearest)
        {
            BlockPos site = _sites[nearest];
            level.ChunkSource.Create(site.X >> 4, site.Z >> 4);
            if (level.GetBlock(site) == AetherPortals.Portal)
                return site;
            _sites.RemoveAt(nearest);
            SetDirty();
        }

        return null;
    }

    protected override void Read(CompoundTag tag)
    {
        int[] sites = tag.GetIntArray(SitesTag);
        for (int i = 0; i + Coordinates <= sites.Length; i += Coordinates)
            _sites.Add(new BlockPos(sites[i], sites[i + 1], sites[i + 2]));
    }

    protected override void Write(CompoundTag tag)
    {
        var sites = new int[_sites.Count * Coordinates];
        for (int i = 0; i < _sites.Count; ++i)
        {
            sites[i * Coordinates] = _sites[i].X;
            sites[i * Coordinates + 1] = _sites[i].Y;
            sites[i * Coordinates + 2] = _sites[i].Z;
        }

        tag.PutIntArray(SitesTag, sites);
    }

    private int GetNearest(BlockPos wanted)
    {
        int nearest = -1;
        long shortest = long.MaxValue;
        for (int i = 0; i < _sites.Count; ++i)
        {
            long x = _sites[i].X - wanted.X;
            long y = _sites[i].Y - wanted.Y;
            long z = _sites[i].Z - wanted.Z;
            long distance = x * x + y * y + z * z;
            if (x is < -Reach or > Reach || z is < -Reach or > Reach || distance >= shortest)
                continue;
            nearest = i;
            shortest = distance;
        }

        return nearest;
    }
}
