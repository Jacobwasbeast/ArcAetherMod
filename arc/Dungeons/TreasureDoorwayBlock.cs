using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons;

public sealed class TreasureDoorwayBlock : Block
{
    internal TreasureDoorwayBlock(Block stone) : base(stone.Material)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North));
    }

    internal static DirectionProperty Facing { get; } =
        DirectionProperty.Create("facing", DirectionPlane.Horizontal);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(Facing, Direction.From2DDataValue(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data2D;

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Facing }, 1);
}
