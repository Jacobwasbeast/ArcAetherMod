using System;
using Arc.Api.Tags;
using ArcAether.Dungeons.Layout;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Gold;

internal sealed class GumdropCave : DungeonPiece
{
    private const int Reach = 7;
    private const int Steps = 30;
    private const double Swell = Steps / 16.0;
    private const double HalfLength = Steps / 8.0;
    private const int LowestEnd = 2;
    private const int EndRange = 3;

    private static readonly Tag<Block> s_holystone = TagRegistry.Block(AetherRegistry.Id("holystone"));

    private readonly long _seed;

    internal GumdropCave(BlockPos center, Random random) : base(new BoundingBox(center.X - Reach, center.Y - Reach,
        center.Z - Reach, center.X + Reach, center.Y + Reach, center.Z + Reach)) => _seed = random.NextLong();

    internal override void Build(Level level, BoundingBox clip, Random random)
    {
        random = new Random(_seed);
        BlockPos center = Box.GetCenter();
        float turn = random.NextFloat() * MathF.PI;
        double x = Mth.Sin(turn) * HalfLength;
        double z = Mth.Cos(turn) * HalfLength;
        int near = LowestEnd + random.NextInt(EndRange);
        int far = LowestEnd + random.NextInt(EndRange);
        for (int i = 0; i <= Steps; ++i)
        {
            double part = i / (double)Steps;
            double width = ((Math.Sin(part * Math.PI) + 1.0) * random.NextDouble() * Swell + 1.0) / 2.0;
            Hollow(level, clip, center.X + x - 2.0 * x * part, center.Y + near + (far - near) * part,
                center.Z + z - 2.0 * z * part, width);
        }
    }

    private static void Hollow(Level level, BoundingBox clip, double x, double y, double z, double width)
    {
        for (int left = Mth.Floor(x - width); left <= Mth.Floor(x + width); ++left)
        for (int low = Mth.Floor(y - width); low <= Mth.Floor(y + width); ++low)
        for (int back = Mth.Floor(z - width); back <= Mth.Floor(z + width); ++back)
        {
            var pos = new BlockPos(left, low, back);
            if (clip.IsInside(pos) && Square((left + 0.5 - x) / width) + Square((low + 0.5 - y) / width) +
                Square((back + 0.5 - z) / width) < 1.0 && IsLand(level.GetBlockState(pos).GetBlock()))
                level.SetBlock(pos, Blocks.Air.DefaultBlockState, Block.UpdateClients, false);
        }
    }

    private static bool IsLand(Block block) => AetherGround.IsSoil(block) || s_holystone.Contains(block);

    private static double Square(double value) => value * value;
}
