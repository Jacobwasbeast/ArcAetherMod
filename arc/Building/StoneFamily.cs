using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;

namespace ArcAether.Building;

internal sealed class StoneFamily
{
    private StoneFamily(StairBlock stairs, SlabBlock slab, WallBlock wall)
    {
        Stairs = stairs;
        Slab = slab;
        Wall = wall;
    }

    internal StairBlock Stairs { get; }
    internal SlabBlock Slab { get; }
    internal WallBlock Wall { get; }

    internal static StoneFamily Register(string name, Block full, MaterialColor color, ArcBlockSettings settings,
        ArcBlockSettings slabSettings)
    {
        StairBlock stairs = BuildingBlocks.AddStairs(name + "_stairs", full, settings);
        SlabBlock slab = BuildingBlocks.AddSlab(name + "_slab", color, slabSettings);
        WallBlock wall = BuildingBlocks.AddWall(name + "_wall", full, settings);
        return new StoneFamily(stairs, slab, wall);
    }
}
