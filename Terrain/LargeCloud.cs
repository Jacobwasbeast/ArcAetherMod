using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain;

internal sealed class LargeCloud
{
    private const int LocalMask = 15;
    private const int Puffs = 64;
    private const int Size = 3;
    private const int LeastPuff = 3 * Size;
    private const int PuffHeight = 2;
    private const int PuffSize = 4 * Size;
    private const int Highest = 32;
    private const int RiseOdds = 10;

    private readonly Dictionary<ChunkPos, HashSet<BlockPos>> _chunks = new();

    internal LargeCloud(Random random, int x, int z)
    {
        bool isForward = random.NextBoolean();
        int y = random.NextInt(Highest);
        int driftX = random.NextInt(3) - 1;
        int driftZ = random.NextInt(3) - 1;
        for (int puff = 0; puff < Puffs; ++puff)
        {
            x += random.NextInt(3) - 1 + driftX;
            y += random.NextInt(RiseOdds) == 0 ? random.NextInt(3) - 1 : 0;
            int step = random.NextInt(3) - 1 + driftZ;
            z += isForward ? step : -step;
            AddPuff(random, x, y, z);
        }
    }

    internal void Add(ChunkPrimer primer, int chunkX, int chunkZ, BlockState state)
    {
        if (!_chunks.TryGetValue(new ChunkPos(chunkX, chunkZ), out HashSet<BlockPos> blocks))
            return;
        foreach (BlockPos pos in blocks)
            CloudKind.Put(primer, pos.X & LocalMask, pos.Y, pos.Z & LocalMask, state);
    }

    private void AddPuff(Random random, int x, int y, int z)
    {
        for (int i = 0; i < random.NextInt(4) + LeastPuff; ++i)
        for (int j = 0; j < PuffHeight; ++j)
        for (int k = 0; k < random.NextInt(4) + LeastPuff; ++k)
        {
            if (y + j < 0 || i + j + k >= PuffSize + random.NextInt(2))
                continue;
            var pos = new BlockPos(x + i, y + j, z + k);
            var chunk = new ChunkPos(pos.X >> 4, pos.Z >> 4);
            if (!_chunks.TryGetValue(chunk, out HashSet<BlockPos> blocks))
                _chunks.Add(chunk, blocks = new HashSet<BlockPos>());
            blocks.Add(pos);
        }
    }
}
