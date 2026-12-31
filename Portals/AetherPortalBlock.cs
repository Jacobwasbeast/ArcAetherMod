using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Portals;

public sealed class AetherPortalBlock : Block
{
    private const int WhooshOdds = 100;
    private const int Specks = 4;
    private const float WhooshVolume = 0.5f;
    private const float WhooshRange = 16.0f;
    private const double SideSpeed = 2.0;
    private const double SideOffset = 0.25;

    private static readonly AABB s_shapeX = AABB.NewPermanent(0.0, 0.0, 0.375, 1.0, 1.0, 0.625);
    private static readonly AABB s_shapeZ = AABB.NewPermanent(0.375, 0.0, 0.0, 0.625, 1.0, 1.0);

    internal AetherPortalBlock() : base(Material.Portal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(PortalBlock.Axis, DirectionAxis.X));
    }

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { PortalBlock.Axis }, 1);

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) =>
        IsAlongX(state) ? s_shapeX : s_shapeZ;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => null;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
    }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsWaterBlocking() => true;

    public override bool CanContainLiquid(BlockState state) => false;

    public override int GetResourceCount(Random random) => 0;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) =>
        ItemInstance.Empty;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos,
        Direction direction) => direction.Axis == (IsAlongX(state) ? DirectionAxis.Z : DirectionAxis.X);

    public override BlockState Rotate(BlockState state, Rotation rotation) => state.SetValue(PortalBlock.Axis,
        rotation.Rotate(PortalShape.AlongOf(state.GetValue(PortalBlock.Axis))).Axis);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!new PortalShape(level, pos, state.GetValue(PortalBlock.Axis)).IsComplete)
            level.SetBlockAndUpdate(pos, Blocks.Air.DefaultBlockState);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!level.IsClientSide && !entity.IsPassenger() && !entity.IsVehicle() && entity.CanChangeDimensions())
            PortalWaits.Touch(entity, pos);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (random.NextInt(WhooshOdds) == 0)
        {
            level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, AetherPortals.Whoosh, SoundSource.Blocks,
                WhooshVolume, random.NextFloat() * 0.4f + 0.8f, false, WhooshRange);
        }

        for (int i = 0; i < Specks; ++i)
            AddSpeck(state, level, pos, random);
    }

    private static void AddSpeck(BlockState state, Level level, BlockPos pos, Random random)
    {
        int side = random.NextInt(2) * 2 - 1;
        double across = 0.5 + SideOffset * side;
        double acrossSpeed = random.NextFloat() * SideSpeed * side;
        double along = random.NextDouble();
        double alongSpeed = (random.NextFloat() - 0.5) * 0.5;
        double y = pos.Y + random.NextDouble();
        double ySpeed = (random.NextFloat() - 0.5) * 0.5;
        if (IsAlongX(state))
            level.AddParticle(AetherPortals.Speck, pos.X + along, y, pos.Z + across, alongSpeed, ySpeed, acrossSpeed,
                System.Array.Empty<int>());
        else
            level.AddParticle(AetherPortals.Speck, pos.X + across, y, pos.Z + along, acrossSpeed, ySpeed, alongSpeed,
                System.Array.Empty<int>());
    }

    private static bool IsAlongX(BlockState state) => state.GetValue(PortalBlock.Axis) == DirectionAxis.X;
}
