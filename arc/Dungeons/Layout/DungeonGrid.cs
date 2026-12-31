using System;
using System.Collections.Generic;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonGrid
{
    private readonly int _spacing;
    private readonly int _spread;
    private readonly int _salt;
    private readonly WorldgenRandom _random = new();

    internal DungeonGrid(int spacing, int separation, int salt)
    {
        _spacing = spacing;
        _spread = spacing - separation;
        _salt = salt;
    }

    internal ChunkPos Find(long seed, int regionX, int regionZ)
    {
        _random.SetLargeFeatureWithSalt(seed, regionX, regionZ, _salt);
        int x = _random.NextInt(_spread);
        return new ChunkPos(regionX * _spacing + x, regionZ * _spacing + _random.NextInt(_spread));
    }

    internal IEnumerable<ChunkPos> FindNear(long seed, int chunkX, int chunkZ, int reach)
    {
        int lastX = JavaMth.FloorDiv(chunkX + reach, _spacing);
        int lastZ = JavaMth.FloorDiv(chunkZ + reach, _spacing);
        for (int x = JavaMth.FloorDiv(chunkX - reach, _spacing); x <= lastX; ++x)
        for (int z = JavaMth.FloorDiv(chunkZ - reach, _spacing); z <= lastZ; ++z)
        {
            ChunkPos chunk = Find(seed, x, z);
            if (Math.Abs(chunk.X - chunkX) <= reach && Math.Abs(chunk.Z - chunkZ) <= reach)
                yield return chunk;
        }
    }
}
