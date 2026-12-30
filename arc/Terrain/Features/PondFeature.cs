using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Terrain.Features;

internal sealed class PondFeature : Feature
{
    private const int Width = 16;
    private const int Height = 8;
    private const int Waterline = 4;
    private const int CellCount = Width * Width * Height;

    internal PondFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (origin.Y <= Waterline)
            return false;
        BlockPos corner = origin.Below(Waterline);
        bool[] basin = Dig(random);
        if (!CanHold(level, corner, basin))
            return false;
        for (int i = 0; i < CellCount; ++i)
        {
            if (basin[i])
                SetBlock(level, At(corner, i), (i % Height < Waterline ? GameBlocks.Water : GameBlocks.Air)
                    .DefaultBlockState, Block.UpdateClients);
        }

        for (int i = 0; i < CellCount; ++i)
        {
            BlockPos ground = At(corner, i).Below();
            if (basin[i] && i % Height >= Waterline && level.GetBlock(ground) == AetherGround.Dirt &&
                level.GetBrightness(LightLayerVariety.Sky, ground.Above()) > 0)
                SetBlock(level, ground, NaturalState.Of(AetherGround.Grass), Block.UpdateClients);
        }

        return true;
    }

    private static bool[] Dig(Random random)
    {
        var basin = new bool[CellCount];
        int blobs = random.NextInt(4) + 4;
        for (int blob = 0; blob < blobs; ++blob)
        {
            double sizeX = random.NextDouble() * 6.0 + 3.0;
            double sizeY = random.NextDouble() * 4.0 + 2.0;
            double sizeZ = random.NextDouble() * 6.0 + 3.0;
            double centerX = random.NextDouble() * (Width - sizeX - 2.0) + 1.0 + sizeX / 2.0;
            double centerY = random.NextDouble() * (Height - sizeY - 4.0) + 2.0 + sizeY / 2.0;
            double centerZ = random.NextDouble() * (Width - sizeZ - 2.0) + 1.0 + sizeZ / 2.0;
            for (int x = 1; x < Width - 1; ++x)
            for (int z = 1; z < Width - 1; ++z)
            for (int y = 1; y < Height - 1; ++y)
            {
                double byX = (x - centerX) / (sizeX / 2.0);
                double byY = (y - centerY) / (sizeY / 2.0);
                double byZ = (z - centerZ) / (sizeZ / 2.0);
                if (byX * byX + byY * byY + byZ * byZ < 1.0)
                    basin[(x * Width + z) * Height + y] = true;
            }
        }

        return basin;
    }

    private static bool CanHold(Level level, BlockPos corner, bool[] basin)
    {
        for (int i = 0; i < CellCount; ++i)
        {
            if (!IsEdge(basin, i))
                continue;
            Material material = level.GetBlockState(At(corner, i)).GetMaterial();
            if (i % Height >= Waterline ? material.IsLiquid() : !material.IsSolid() && material != Material.Water)
                return false;
        }

        return true;
    }

    private static bool IsEdge(bool[] basin, int i)
    {
        int x = i / Height / Width;
        int y = i % Height;
        int z = i / Height % Width;
        return !basin[i] && (x < Width - 1 && basin[i + Width * Height] || x > 0 && basin[i - Width * Height] ||
            z < Width - 1 && basin[i + Height] || z > 0 && basin[i - Height] ||
            y < Height - 1 && basin[i + 1] || y > 0 && basin[i - 1]);
    }

    private static BlockPos At(BlockPos corner, int i) =>
        corner.Offset(i / Height / Width, i % Height, i / Height % Width);
}
