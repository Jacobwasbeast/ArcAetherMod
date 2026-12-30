using System;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Levels.Chunks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Terrain;

internal sealed class CloudKind
{
    private const int Width = 16;
    private const int HalfWidth = 8;
    private const int LeastPuff = 3;
    private const int PuffHeight = 2;
    private const int PuffSize = 4;

    private readonly BlockState _state;
    private readonly int _rarity;
    private readonly int _puffs;
    private readonly int _lowest;
    private readonly int _highest;

    internal CloudKind(Block block, int rarity, int puffs, int lowest, int highest)
    {
        _state = block.DefaultBlockState.SetValue(DoubleDrops.Property, true);
        _rarity = rarity;
        _puffs = puffs;
        _lowest = lowest;
        _highest = highest;
    }

    internal void Add(ChunkPrimer primer, Random random, int x, int z)
    {
        if (random.NextInt(_rarity) != 0)
            return;
        int y = _lowest + random.NextInt(_highest - _lowest + 1);
        bool isBackward = random.NextBoolean();
        x += random.NextInt(Width) - random.NextInt(HalfWidth);
        z += random.NextInt(Width) + (isBackward ? HalfWidth : 0) - random.NextInt(HalfWidth);
        for (int puff = 0; puff < _puffs; ++puff)
        {
            x += random.NextInt(2);
            y += random.NextBoolean() ? random.NextInt(3) - 1 : 0;
            z += isBackward ? -random.NextInt(2) : random.NextInt(2);
            AddPuff(primer, random, x, y, z);
        }
    }

    private void AddPuff(ChunkPrimer primer, Random random, int x, int y, int z)
    {
        for (int i = 0; i < random.NextInt(2) + LeastPuff; ++i)
        for (int j = 0; j < PuffHeight; ++j)
        for (int k = 0; k < random.NextInt(2) + LeastPuff; ++k)
        {
            if (i + j + k < PuffSize + random.NextInt(2))
                Put(primer, x + i, y + j, z + k, _state);
        }
    }

    internal static void Put(ChunkPrimer primer, int x, int y, int z, BlockState state)
    {
        if ((uint)x < Width && (uint)z < Width && primer.GetState(x, y, z).GetMaterial() == Material.Air)
            primer.SetState(x, y, z, state);
    }
}
