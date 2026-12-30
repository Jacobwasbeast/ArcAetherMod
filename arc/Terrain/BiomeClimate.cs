using System;

namespace ArcAether.Terrain;

internal readonly struct BiomeClimate
{
    private static readonly BiomeClimate[] s_all =
    {
        new(SkyBiome.Meadow, -1.0, -0.8, -1.0, 1.0),
        new(SkyBiome.Meadow, -0.8, 0.0, -1.0, 0.0),
        new(SkyBiome.Forest, -0.8, 0.0, 0.0, 1.0),
        new(SkyBiome.Grove, 0.0, 0.4, -1.0, 0.0),
        new(SkyBiome.Forest, 0.0, 0.4, 0.0, 0.8),
        new(SkyBiome.Grove, 0.0, 0.4, 0.8, 1.0),
        new(SkyBiome.Grove, 0.4, 0.93, -1.0, -0.1),
        new(SkyBiome.Forest, 0.4, 0.93, -0.1, 1.0),
        new(SkyBiome.Meadow, 0.93, 0.94, -1.0, -0.6),
        new(SkyBiome.Grove, 0.93, 0.94, -0.6, -0.3),
        new(SkyBiome.Forest, 0.93, 0.94, -0.3, 1.0),
        new(SkyBiome.Meadow, 0.94, 1.0, -1.0, -0.1),
        new(SkyBiome.Woodland, 0.94, 1.0, -0.1, 0.8)
    };

    private readonly SkyBiome _biome;
    private readonly double _coldest;
    private readonly double _hottest;
    private readonly double _driest;
    private readonly double _wettest;

    private BiomeClimate(SkyBiome biome, double coldest, double hottest, double driest, double wettest)
    {
        _biome = biome;
        _coldest = coldest;
        _hottest = hottest;
        _driest = driest;
        _wettest = wettest;
    }

    internal static SkyBiome Find(double temperature, double humidity)
    {
        SkyBiome nearest = SkyBiome.Meadow;
        double shortest = double.MaxValue;
        foreach (BiomeClimate climate in s_all)
        {
            double distance = climate.GetDistance(temperature, humidity);
            if (distance >= shortest)
                continue;
            shortest = distance;
            nearest = climate._biome;
        }

        return nearest;
    }

    private double GetDistance(double temperature, double humidity)
    {
        double heat = Miss(temperature, _coldest, _hottest);
        double water = Miss(humidity, _driest, _wettest);
        return heat * heat + water * water;
    }

    private static double Miss(double value, double least, double most) =>
        Math.Max(0.0, Math.Max(least - value, value - most));
}
