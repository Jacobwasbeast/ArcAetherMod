using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Terrain;

internal readonly struct IslandColumn
{
    private readonly double[] _west;
    private readonly double[] _east;
    private readonly double[] _southWest;
    private readonly double[] _southEast;
    private readonly double _alongX;
    private readonly double _alongZ;

    internal IslandColumn(double[] west, double[] east, double[] southWest, double[] southEast, double alongX,
        double alongZ)
    {
        _west = west;
        _east = east;
        _southWest = southWest;
        _southEast = southEast;
        _alongX = alongX;
        _alongZ = alongZ;
    }

    internal bool IsSolid(int y)
    {
        if ((uint)y >= IslandNoise.Height)
            return false;
        int row = y / IslandNoise.CellHeight;
        return JavaMth.Lerp(y % IslandNoise.CellHeight / (double)IslandNoise.CellHeight, Blend(row),
            Blend(row + 1)) > 0.0;
    }

    internal int FindTop()
    {
        for (int y = IslandNoise.Height; y > 0; --y)
            if (IsSolid(y - 1))
                return y;
        return 0;
    }

    private double Blend(int row) =>
        JavaMth.Lerp2(_alongX, _alongZ, _west[row], _east[row], _southWest[row], _southEast[row]);
}
