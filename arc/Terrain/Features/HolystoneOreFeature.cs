using System;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Levels.Generation.Noise;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Terrain.Features;

internal sealed class HolystoneOreFeature : Feature
{
    private const float LengthShare = 8.0f;
    private const double WidthShare = 16.0;

    private static readonly Tag<Block> s_replaced = TagRegistry.Block(AetherRegistry.Id("holystone_ore_replaceables"));

    private readonly Block _ore;
    private readonly int _size;
    private readonly float _hidden;

    internal HolystoneOreFeature(Block ore, int size, float hidden) : base(false)
    {
        _ore = ore;
        _size = size;
        _hidden = hidden;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        BlockState ore = NaturalState.Of(_ore);
        double angle = random.NextFloat() * Math.PI;
        double reachX = Math.Sin(angle) * _size / LengthShare;
        double reachZ = Math.Cos(angle) * _size / LengthShare;
        double startY = origin.Y + random.NextInt(3) - 2;
        double endY = origin.Y + random.NextInt(3) - 2;
        for (int i = 0; i < _size; ++i)
        {
            double along = i / (double)_size;
            double width = random.NextDouble() * _size / WidthShare;
            double radius = ((Math.Sin(Math.PI * along) + 1.0) * width + 1.0) / 2.0;
            Fill(level, random, ore, origin.X + JavaMth.Lerp(along, reachX, -reachX),
                JavaMth.Lerp(along, startY, endY), origin.Z + JavaMth.Lerp(along, reachZ, -reachZ), radius);
        }

        return true;
    }

    private void Fill(Level level, Random random, BlockState ore, double x, double y, double z, double radius)
    {
        int bottom = Math.Max(0, JavaMth.Floor(y - radius));
        for (int blockX = JavaMth.Floor(x - radius); blockX <= x + radius; ++blockX)
        for (int blockY = bottom; blockY <= y + radius; ++blockY)
        for (int blockZ = JavaMth.Floor(z - radius); blockZ <= z + radius; ++blockZ)
        {
            double byX = (blockX + 0.5 - x) / radius;
            double byY = (blockY + 0.5 - y) / radius;
            double byZ = (blockZ + 0.5 - z) / radius;
            if (byX * byX + byY * byY + byZ * byZ >= 1.0)
                continue;
            var pos = new BlockPos(blockX, blockY, blockZ);
            if (s_replaced.Contains(level.GetBlock(pos)) && MayShow(level, random, pos))
                SetBlock(level, pos, ore, Block.UpdateClients);
        }
    }

    private bool MayShow(Level level, Random random, BlockPos pos)
    {
        if (_hidden <= 0.0f || random.NextFloat() >= _hidden)
            return true;
        foreach (Direction side in Direction.Values)
            if (level.IsEmptyBlock(pos.Relative(side)))
                return false;
        return true;
    }
}
