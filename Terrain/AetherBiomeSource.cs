using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Generation.Noise;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Terrain;

internal sealed class AetherBiomeSource : BiomeSource
{
    private const double Scale = 0.25;
    private const double ShiftScale = 4.0;
    private const int TemperatureOctave = -8;
    private const int HumidityOctave = -7;
    private const int ShiftOctave = -3;

    private readonly NormalNoise _temperature;
    private readonly NormalNoise _humidity;
    private readonly NormalNoise _shift;

    internal AetherBiomeSource(long seed)
    {
        var random = new WorldgenRandom(seed);
        _temperature = new NormalNoise(random, TemperatureOctave, new List<double> { 1.5, 0.0, 1.0, 0.0, 0.0, 0.0 });
        _humidity = new NormalNoise(random, HumidityOctave, new List<double> { 1.0, 1.0, 0.0, 0.0, 0.0, 0.0 });
        _shift = new NormalNoise(random, ShiftOctave, new List<double> { 1.0, 1.0, 1.0, 0.0 });
    }

    internal SkyBiome GetKind(int blockX, int blockZ) => GetCell(blockX >> 2, blockZ >> 2);

    public override Biome GetBiome(BlockPos pos) => AetherBiomes.Get(GetKind(pos.X, pos.Z));

    public override Biome GetBiome(BlockPos pos, Biome fallback) => GetBiome(pos);

    public override void GetRawBiomeBlock(ref Biome[] biomes, int x, int z, int width, int height)
    {
        Array.Resize(ref biomes, width * height);
        for (int i = 0; i < biomes.Length; ++i)
            biomes[i] = AetherBiomes.Get(GetCell(x + i % width, z + i / width));
    }

    public override void GetRawBiomeIndices(ref int[] biomeIndices, int x, int z, int width, int height)
    {
        Array.Resize(ref biomeIndices, width * height);
        for (int i = 0; i < biomeIndices.Length; ++i)
            biomeIndices[i] = AetherBiomes.Get(GetCell(x + i % width, z + i / width)).Id;
    }

    public override void GetBiomeBlock(ref Biome[] biomes, int x, int z, int width, int height, bool useCache)
    {
        Array.Resize(ref biomes, width * height);
        for (int i = 0; i < biomes.Length; ++i)
            biomes[i] = AetherBiomes.Get(GetKind(x + i % width, z + i / width));
    }

    public override byte[] GetBiomeIndexBlock(int x, int z, int width, int height)
    {
        byte[] indices = null;
        GetBiomeIndexBlock(ref indices, x, z, width, height, false);
        return indices;
    }

    public override void GetBiomeIndexBlock(ref byte[] biomeIndices, int x, int z, int width, int height,
        bool useCache)
    {
        Array.Resize(ref biomeIndices, width * height);
        for (int i = 0; i < biomeIndices.Length; ++i)
            biomeIndices[i] = (byte)AetherBiomes.Get(GetKind(x + i % width, z + i / width)).Id;
    }

    public override bool ContainsOnly(int x, int z, int radius, List<Biome> biomes)
    {
        for (int cellZ = z - radius >> 2; cellZ <= z + radius >> 2; ++cellZ)
        for (int cellX = x - radius >> 2; cellX <= x + radius >> 2; ++cellX)
        {
            if (!biomes.Contains(AetherBiomes.Get(GetCell(cellX, cellZ))))
                return false;
        }

        return true;
    }

    public override BlockPos? FindBiome(int x, int z, int radius, List<Biome> biomes, Random random)
    {
        BlockPos? result = null;
        int found = 0;
        for (int cellZ = z - radius >> 2; cellZ <= z + radius >> 2; ++cellZ)
        for (int cellX = x - radius >> 2; cellX <= x + radius >> 2; ++cellX)
        {
            if (!biomes.Contains(AetherBiomes.Get(GetCell(cellX, cellZ))))
                continue;
            if (result == null || random.NextInt(found + 1) == 0)
                result = new BlockPos(cellX << 2, 0, cellZ << 2);
            ++found;
        }

        return result;
    }

    public override bool IsFixedBiome() => false;

    public override Biome GetFixedBiome() => null;

    private SkyBiome GetCell(int cellX, int cellZ)
    {
        double shiftX = _shift.GetValue(cellX, 0.0, cellZ) * ShiftScale;
        double shiftZ = _shift.GetValue(cellZ, cellX, 0.0) * ShiftScale;
        double x = (cellX << 2) * Scale + shiftX;
        double z = (cellZ << 2) * Scale + shiftZ;
        return BiomeClimate.Find(_temperature.GetValue(x, 0.0, z), _humidity.GetValue(x, 0.0, z));
    }
}
