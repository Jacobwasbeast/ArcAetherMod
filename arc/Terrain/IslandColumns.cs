using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Terrain;

internal sealed class IslandColumns
{
    private readonly IslandNoise _noise;
    private readonly Dictionary<long, double[]> _corners = new();

    internal IslandColumns(IslandNoise noise) => _noise = noise;

    internal IslandColumn Get(int x, int z)
    {
        int cellX = JavaMth.FloorDiv(x, IslandNoise.CellWidth);
        int cellZ = JavaMth.FloorDiv(z, IslandNoise.CellWidth);
        return new IslandColumn(GetCorner(cellX, cellZ), GetCorner(cellX + 1, cellZ), GetCorner(cellX, cellZ + 1),
            GetCorner(cellX + 1, cellZ + 1),
            (x - cellX * IslandNoise.CellWidth) / (double)IslandNoise.CellWidth,
            (z - cellZ * IslandNoise.CellWidth) / (double)IslandNoise.CellWidth);
    }

    internal bool IsCovered(BoundingBox box)
    {
        foreach (IslandColumn column in GetAround(box))
            for (int y = box.Y0 - 1; y <= box.Y1 + 1; ++y)
                if (!column.IsSolid(y))
                    return false;
        return true;
    }

    internal IslandColumn[] GetAround(BoundingBox box) => new[]
    {
        Get(box.X0 - 1, box.Z0 - 1), Get(box.X0 - 1, box.Z1 + 1), Get(box.X1 + 1, box.Z0 - 1),
        Get(box.X1 + 1, box.Z1 + 1)
    };

    private double[] GetCorner(int cellX, int cellZ)
    {
        long key = (long)cellX << 32 | (uint)cellZ;
        if (!_corners.TryGetValue(key, out double[] corner))
            _corners.Add(key, corner = _noise.SampleColumn(cellX, cellZ));
        return corner;
    }
}
