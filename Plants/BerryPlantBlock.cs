using ArcAether.Ground;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcAether.Plants;

public abstract class BerryPlantBlock : AetherPlantBlock
{
    protected BerryPlantBlock(AABB shape) : base(shape)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(DoubleDrops.Property, false));
    }

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(DoubleDrops.Property, DoubleDrops.FromBit(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => DoubleDrops.ToBit(state);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { DoubleDrops.Property }, 1);

    internal BlockState Matching(BlockState state) =>
        DefaultBlockState.SetValue(DoubleDrops.Property, state.GetValue(DoubleDrops.Property));
}
