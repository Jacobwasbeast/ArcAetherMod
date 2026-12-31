using System.Collections.Generic;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Clouds;

public class AercloudBlock : HalfTransparentBlock
{
    private const double Drag = 0.005;
    private const float FastFall = 2.5f;
    private const float Shade = 0.25f;

    private static readonly AABB s_film = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.000625, 1.0);
    private static readonly AABB s_cushion = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.9, 1.0);
    private static readonly AABB s_full = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0, 1.0);

    internal AercloudBlock(string name, MaterialColor color) : base(name, Material.Wool, false, color)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(DoubleDrops.Property, false));
        SetLightBlock(1);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        entity.FallDistance = 0.0f;
        if (entity.Yd < 0.0 && entity is not IProjectile)
            entity.Yd *= Drag;
        entity.OnGround = entity is LivingEntity && (entity is not Player player || !player.Abilities.Flying);
    }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
    }

    public override float GetShadeBrightness(BlockState state) => Shade;

    public override bool IsViewBlocking(BlockState state) => false;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AABB floor = GetFloor(entity);
        if (floor != null && level.GetBlock(pos.Above()) is AercloudBlock)
            floor = s_full;
        else if (IsFallingFast(entity))
            floor = s_cushion;
        if (floor != null)
            AddCollisionAABB(pos, entityBox, collidingBoxes, floor);
    }

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(DoubleDrops.Property, DoubleDrops.FromBit(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => DoubleDrops.ToBit(state);

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { DoubleDrops.Property }, 1);

    protected virtual AABB GetFloor(Entity entity) => s_film;

    private static bool IsFallingFast(Entity entity) =>
        entity != null && entity.FallDistance > FastFall &&
        !(entity is LivingEntity living && living.IsFallFlying());
}
