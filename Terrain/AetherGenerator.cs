using System;
using System.Collections.Generic;
using ArcAether.Building;
using ArcAether.Clouds;
using ArcAether.Dungeons;
using ArcAether.Dungeons.Layout;
using ArcAether.Ground;
using ArcAether.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation;
using ConsolesForever.Levels.Generation.Noise;
using ConsolesForever.Levels.Generation.Structures;

namespace ArcAether.Terrain;

public sealed class AetherGenerator : ChunkGenerator
{
    private const int Width = 16;
    private const int HalfWidth = 8;
    private const int Height = 256;
    private const int SurfaceOctave = -6;
    private const double SoilVariation = 2.75;
    private const double SoilDepth = 3.0;
    private const double SoilRoughness = 0.25;

    private static readonly List<MobSpawnerData> s_noMobs = new();

    private readonly Level _level;
    private readonly AetherBiomeSource _biomes;
    private readonly IslandNoise _islands;
    private readonly NormalNoise _surface;
    private readonly CloudField _clouds;
    private readonly DungeonAtlas _dungeons;
    private readonly DungeonFinder[] _finders;
    private readonly List<DungeonPlan> _plans = new();
    private readonly IslandDecorator _decorator;
    private readonly bool[] _isSolid = new bool[Width * Width * IslandNoise.Height];

    internal AetherGenerator(Level level)
    {
        _level = level;
        long seed = level.GetSeed();
        _biomes = level.GetBiomeSource() as AetherBiomeSource ?? new AetherBiomeSource(seed);
        _islands = new IslandNoise(seed);
        _surface = new NormalNoise(new WorldgenRandom(seed), SurfaceOctave, new List<double> { 1.0, 1.0, 1.0 });
        _clouds = new CloudField(seed);
        _dungeons = new DungeonAtlas(seed, _islands);
        _finders = Array.ConvertAll(DungeonKind.All, kind => new DungeonFinder(_dungeons, kind));
        _decorator = new IslandDecorator(level, _biomes, _dungeons);
        LevelSize = level.GetLevelData().GetXZSize();
        ConfigureStructures(level, level.GetLevelData().IsGenerateMapFeatures(), false);
    }

    public override LevelChunk CreateChunk(int chunkX, int chunkZ)
    {
        var primer = new ChunkPrimer(false, new ushort[Width * Width * Height]);
        _islands.Fill(chunkX, chunkZ, _isSolid);
        BuildIslands(primer, chunkX * Width, chunkZ * Width);
        _clouds.Fill(primer, chunkX, chunkZ);
        if (AdditionalStructures != null)
            StructureStages.Prepare(AdditionalStructures, chunkX, chunkZ, primer, null);
        var chunk = new LevelChunk(_level, primer, chunkX, chunkZ);
        for (int i = 0; i < chunk.Biomes.Length; ++i)
        {
            SkyBiome biome = _biomes.GetKind(chunkX * Width + i % Width, chunkZ * Width + i / Width);
            chunk.Biomes[i] = (byte)AetherBiomes.Get(biome).Id;
        }

        chunk.RecalcHeightmap();
        return chunk;
    }

    public override void PostProcess(int chunkX, int chunkZ)
    {
        if (AdditionalStructures != null)
            StructureStages.Place(AdditionalStructures, new ChunkPos(chunkX, chunkZ), null);
        var clip = new BoundingBox(chunkX * Width + HalfWidth, 0, chunkZ * Width + HalfWidth,
            chunkX * Width + HalfWidth + Width - 1, Height - 1, chunkZ * Width + HalfWidth + Width - 1);
        _dungeons.CollectAirborne(chunkX, chunkZ, _plans);
        BuildDungeons(clip);
        _decorator.Decorate(chunkX, chunkZ);
        _dungeons.CollectBronze(chunkX, chunkZ, _plans);
        BuildDungeons(clip);
    }

    public override bool PostProcessLoadedChunk(LevelChunk chunk, int chunkX, int chunkZ) => false;

    public override List<MobSpawnerData> GetMobsAt(MobCategory category, BlockPos pos) =>
        _dungeons.IsQuietAt(pos) ? s_noMobs : _level.GetBiome(pos).GetMobs(category);

    public override void GetStructureFeatures(List<StructureFeature> features)
    {
        base.GetStructureFeatures(features);
        features.AddRange(_finders);
    }

    public override void RecreateLogicStructuresForChunk(LevelChunk chunk, int chunkX, int chunkZ)
    {
        if (AdditionalStructures != null)
            StructureStages.Restore(AdditionalStructures);
    }

    private void BuildDungeons(BoundingBox clip)
    {
        foreach (DungeonPlan plan in _plans)
            plan.Build(_level, clip);
    }

    private void BuildIslands(ChunkPrimer primer, int cornerX, int cornerZ)
    {
        BlockState stone = AetherMasonry.Holystone.DefaultBlockState.SetValue(DoubleDrops.Property, true);
        BlockState grass = AetherGround.Grass.DefaultBlockState.SetValue(DoubleDrops.Property, true);
        BlockState dirt = AetherGround.Dirt.DefaultBlockState.SetValue(DoubleDrops.Property, true);
        var random = new WorldgenRandom();
        random.SetBaseChunkSeed(cornerX, cornerZ);
        for (int z = 0; z < Width; ++z)
        for (int x = 0; x < Width; ++x)
        {
            int soil = (int)(_surface.GetValue(cornerX + x, 0.0, cornerZ + z) * SoilVariation + SoilDepth +
                random.NextDouble() * SoilRoughness);
            int depth = 0;
            for (int y = IslandNoise.Height - 1; y >= 0; --y)
            {
                if (!_isSolid[IslandNoise.IndexOf(x, y, z)])
                {
                    depth = 0;
                    continue;
                }

                primer.SetState(x, y, z, depth == 0 ? grass : depth <= soil ? dirt : stone);
                ++depth;
            }
        }
    }
}
