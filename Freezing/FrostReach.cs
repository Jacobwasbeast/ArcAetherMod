using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcAether.Freezing;

internal sealed class FrostReach
{
    private const float IcestoneReachSquared = 8.0f;
    private const float WearerReachSquared = 1.9f * 1.9f;

    internal FrostReach(float squaredRadius)
    {
        var offsets = new List<BlockPos>();
        int radius = (int)System.MathF.Sqrt(squaredRadius);
        for (int y = -radius; y <= radius; ++y)
            for (int x = -radius; x <= radius; ++x)
                for (int z = -radius; z <= radius; ++z)
                    if (x * x + y * y + z * z <= squaredRadius)
                        offsets.Add(new BlockPos(x, y, z));
        Offsets = offsets.ToArray();
    }

    internal static FrostReach Icestone { get; } = new(IcestoneReachSquared);

    internal static FrostReach Wearer { get; } = new(WearerReachSquared);

    internal BlockPos[] Offsets { get; }
}
