using System;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Terrain;

internal sealed class IslandNoise
{
    internal const int Height = 128;
    internal const int CellWidth = 8;
    internal const int CellHeight = 4;
    internal const int Rows = Height / CellHeight + 1;

    private const int Width = 16;
    private const int Columns = Width / CellWidth + 1;
    private const int LimitOctaves = 16;
    private const int ChoiceOctaves = 8;
    private const double Scale = 684.412 * 0.25;
    private const double SideFactor = 80.0;
    private const double RiseFactor = 160.0;
    private const double Smear = Scale * 8.0;
    private const double LimitScale = 512.0;
    private const double NoiseScale = 128.0;
    private const double NoiseOffset = -0.13;
    private const double TopValue = -0.2;
    private const double BottomValue = -0.1;
    private const double Offset = -0.05;
    private const int BottomStart = 8;
    private const int BottomEnd = 40;
    private const int TopStart = 56;

    private readonly JavaPerlinNoise _low;
    private readonly JavaPerlinNoise _high;
    private readonly JavaPerlinNoise _choice;
    private readonly double[] _corners = new double[Columns * Columns * Rows];

    internal IslandNoise(long seed)
    {
        var random = new WorldgenRandom(seed);
        _low = new JavaPerlinNoise(random, 1 - LimitOctaves, 0);
        _high = new JavaPerlinNoise(random, 1 - LimitOctaves, 0);
        _choice = new JavaPerlinNoise(random, 1 - ChoiceOctaves, 0);
    }

    internal static int IndexOf(int x, int y, int z) => (z * Width + x) * Height + y;

    internal void Fill(int chunkX, int chunkZ, bool[] isSolid)
    {
        for (int column = 0; column < Columns * Columns; ++column)
        for (int row = 0; row < Rows; ++row)
        {
            _corners[column * Rows + row] = Sample(chunkX * Width + column % Columns * CellWidth, row * CellHeight,
                chunkZ * Width + column / Columns * CellWidth);
        }

        for (int z = 0; z < Width; ++z)
        for (int x = 0; x < Width; ++x)
            FillColumn(x, z, isSolid);
    }

    internal double[] SampleColumn(int cellX, int cellZ)
    {
        var column = new double[Rows];
        for (int row = 0; row < Rows; ++row)
            column[row] = Sample(cellX * CellWidth, row * CellHeight, cellZ * CellWidth);
        return column;
    }

    private void FillColumn(int x, int z, bool[] isSolid)
    {
        int corner = (z / CellWidth * Columns + x / CellWidth) * Rows;
        double alongX = x % CellWidth / (double)CellWidth;
        double alongZ = z % CellWidth / (double)CellWidth;
        double below = Blend(corner, alongX, alongZ);
        for (int row = 1; row < Rows; ++row)
        {
            double above = Blend(corner + row, alongX, alongZ);
            for (int step = 0; step < CellHeight; ++step)
                isSolid[IndexOf(x, (row - 1) * CellHeight + step, z)] =
                    JavaMth.Lerp(step / (double)CellHeight, below, above) > 0.0;
            below = above;
        }
    }

    private double Blend(int corner, double alongX, double alongZ) => JavaMth.Lerp2(alongX, alongZ, _corners[corner],
        _corners[corner + Rows], _corners[corner + Columns * Rows], _corners[corner + (Columns + 1) * Rows]);

    private double Sample(int x, int y, int z)
    {
        double fromBottom = Math.Clamp((y - BottomStart) / (double)(BottomEnd - BottomStart), 0.0, 1.0);
        double fromTop = Math.Clamp((Height - y) / (double)(Height - TopStart), 0.0, 1.0);
        double density = fromBottom * fromTop == 0.0 ? 0.0 : SampleNoise(x * Scale, y * Scale, z * Scale) + NoiseOffset;
        density = JavaMth.Lerp(fromTop, TopValue, density);
        return JavaMth.Lerp(fromBottom, BottomValue, density) + Offset;
    }

    private double SampleNoise(double x, double y, double z)
    {
        double choice = 0.0;
        for (int octave = 0; octave < ChoiceOctaves; ++octave)
        {
            choice += SampleOctave(_choice, octave, x / SideFactor, y / RiseFactor, z / SideFactor,
                Smear / RiseFactor);
        }

        choice = (choice / 10.0 + 1.0) / 2.0;
        double low = choice >= 1.0 ? 0.0 : SampleLimit(_low, x, y, z);
        double high = choice <= 0.0 ? 0.0 : SampleLimit(_high, x, y, z);
        return JavaMth.ClampedLerp(low, high, choice) / NoiseScale;
    }

    private static double SampleLimit(JavaPerlinNoise noise, double x, double y, double z)
    {
        double sum = 0.0;
        for (int octave = 0; octave < LimitOctaves; ++octave)
            sum += SampleOctave(noise, octave, x, y, z, Smear);
        return sum / LimitScale;
    }

    private static double SampleOctave(JavaPerlinNoise noise, int octave, double x, double y, double z, double smear)
    {
        double frequency = 1.0 / (1 << octave);
        return noise.GetOctaveNoise(octave).Noise(JavaPerlinNoise.Wrap(x * frequency),
            JavaPerlinNoise.Wrap(y * frequency), JavaPerlinNoise.Wrap(z * frequency), smear * frequency,
            y * frequency) / frequency;
    }
}
