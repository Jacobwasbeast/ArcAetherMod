using System.Collections.Generic;
using ArcAether.Clouds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Terrain;

internal sealed class CloudField
{
    private const int Width = 16;
    private const int Behind = 2;
    private const int Ahead = 1;
    private const int LargeSpacing = 6;
    private const int LargeSpread = 3;
    private const int LargeReach = 9;
    private const int LargeSalt = 15536586;
    private const int Remembered = 32;

    private readonly long _seed;
    private readonly WorldgenRandom _random = new();
    private readonly CloudKind[] _kinds =
    {
        new(AetherClouds.Cold, 7, 16, 32, 96),
        new(AetherClouds.Blue, 24, 8, 32, 96),
        new(AetherClouds.Golden, 75, 4, 96, 128)
    };

    private readonly Dictionary<long, LargeCloud> _large = new();
    private readonly Queue<long> _order = new();
    private readonly BlockState _largeState =
        AetherClouds.Cold.DefaultBlockState.SetValue(Ground.DoubleDrops.Property, true);

    internal CloudField(long seed) => _seed = seed;

    internal void Fill(ChunkPrimer primer, int chunkX, int chunkZ)
    {
        AddLarge(primer, chunkX, chunkZ);
        for (int sourceZ = chunkZ - Behind; sourceZ <= chunkZ + Ahead; ++sourceZ)
        for (int sourceX = chunkX - Behind; sourceX <= chunkX + Ahead; ++sourceX)
        {
            _random.SetLargeFeatureSeed(_seed, sourceX, sourceZ);
            foreach (CloudKind kind in _kinds)
                kind.Add(primer, _random, (sourceX - chunkX) * Width, (sourceZ - chunkZ) * Width);
        }
    }

    private void AddLarge(ChunkPrimer primer, int chunkX, int chunkZ)
    {
        int lastX = JavaMth.FloorDiv(chunkX + LargeReach, LargeSpacing);
        int lastZ = JavaMth.FloorDiv(chunkZ + LargeReach, LargeSpacing);
        for (int regionX = JavaMth.FloorDiv(chunkX - LargeReach, LargeSpacing); regionX <= lastX; ++regionX)
        for (int regionZ = JavaMth.FloorDiv(chunkZ - LargeReach, LargeSpacing); regionZ <= lastZ; ++regionZ)
            FindLarge(regionX, regionZ).Add(primer, chunkX, chunkZ, _largeState);
    }

    private LargeCloud FindLarge(int regionX, int regionZ)
    {
        long key = (long)regionX << 32 | (uint)regionZ;
        if (_large.TryGetValue(key, out LargeCloud cloud))
            return cloud;
        _random.SetLargeFeatureWithSalt(_seed, regionX, regionZ, LargeSalt);
        int x = regionX * LargeSpacing + _random.NextInt(LargeSpread);
        int z = regionZ * LargeSpacing + _random.NextInt(LargeSpread);
        _random.SetLargeFeatureSeed(_seed, x, z);
        cloud = new LargeCloud(_random, x * Width, z * Width);
        _large.Add(key, cloud);
        _order.Enqueue(key);
        if (_order.Count > Remembered)
            _large.Remove(_order.Dequeue());
        return cloud;
    }
}
