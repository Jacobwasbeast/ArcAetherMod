using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;

namespace ArcAether.Plants;

public sealed class PottedPlantBlock : FlowerPotBlock
{
    private const int NoLegacyData = -1;

    internal PottedPlantBlock(Block plant) : base(plant, NoLegacyData)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;
}
