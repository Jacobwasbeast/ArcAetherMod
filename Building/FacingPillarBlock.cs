using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcAether.Building;

public sealed class FacingPillarBlock : Block
{
    internal FacingPillarBlock() : base(Material.Stone, MaterialColor.Quartz)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP));
    }

    private static DirectionProperty Facing { get; } = DirectionProperty.Create("facing");

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) => DefaultBlockState.SetValue(Facing, direction);

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(Facing, Direction.From3DDataValue(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data3D;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Facing }, 1);
}
