using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcAether.Ground;

public class DoubleDropBlock : Block
{
    internal DoubleDropBlock(Material material, MaterialColor color) : base(material, color)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(DoubleDrops.Property, false));
    }

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(DoubleDrops.Property, DoubleDrops.FromBit(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => DoubleDrops.ToBit(state);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { DoubleDrops.Property }, 1);
}
