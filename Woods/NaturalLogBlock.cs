using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcAether.Woods;

public sealed class NaturalLogBlock : SkyrootLogBlock
{
    internal NaturalLogBlock(MaterialColor heart, MaterialColor bark) : base(heart, bark)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(RotatedPillarBlockAxisProperty, DirectionAxis.Y)
            .SetValue(DoubleDrops.Property, false));
    }

    public override BlockState GetBlockState(int data) =>
        base.GetBlockState(data).SetValue(DoubleDrops.Property, DoubleDrops.FromBit(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) =>
        base.ConvertBlockStateToLegacyData(state) | DoubleDrops.ToBit(state);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { RotatedPillarBlockAxisProperty, DoubleDrops.Property }, 2);
}
