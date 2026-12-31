using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain.Features;

internal sealed class QuicksoilShelfFeature : Feature
{
    private const int Width = 16;
    private const int Highest = 48;
    private const int Radius = 3;
    private const int RadiusSquared = 12;

    internal QuicksoilShelfFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        BlockState quicksoil = NaturalState.Of(AetherGround.Quicksoil);
        for (int column = 0; column < Width * Width; ++column)
        for (int y = 0; y < Highest; ++y)
        {
            var pos = new BlockPos(origin.X + column % Width, y, origin.Z + column / Width);
            if (!level.IsEmptyBlock(pos) || level.GetBlock(pos.Above()) != AetherGround.Grass ||
                !level.IsEmptyBlock(pos.Above(2)))
                continue;
            PlaceDisk(level, pos, quicksoil);
            break;
        }

        return true;
    }

    private void PlaceDisk(Level level, BlockPos center, BlockState quicksoil)
    {
        for (int x = -Radius; x <= Radius; ++x)
        for (int z = -Radius; z <= Radius; ++z)
        {
            BlockPos pos = center.Offset(x, 0, z);
            if (x * x + z * z <= RadiusSquared && level.IsEmptyBlock(pos))
                SetBlock(level, pos, quicksoil, Block.UpdateClients);
        }
    }
}
