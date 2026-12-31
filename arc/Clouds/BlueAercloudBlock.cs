using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using ArcAether.Feats;

namespace ArcAether.Clouds;

public sealed class BlueAercloudBlock : AercloudBlock
{
    private const double Bounce = 2.0;
    private const int Droplets = 50;
    private const int StillDroplets = 10;

    internal BlueAercloudBlock() : base("blue_aercloud", MaterialColor.ColorLightBlue)
    {
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (entity.IsSneaking())
        {
            base.EntityInside(level, pos, state, entity);
            return;
        }

        entity.FallDistance = 0.0f;
        entity.Yd = Bounce;
        if (entity is Player player)
            AetherFeats.Bounced.Give(player);
        if (level.IsClientSide)
            Splash(level, pos, entity.Y == entity.YOld ? StillDroplets : Droplets);
        if (entity is not IProjectile)
            entity.OnGround = false;
    }

    protected override AABB GetFloor(Entity entity) => entity == null ? base.GetFloor(null) : null;

    private static void Splash(Level level, BlockPos pos, int count)
    {
        for (int i = 0; i < count; ++i)
            level.AddParticle(ParticleType.ParticleSplash, pos.X + level.Random.NextDouble(),
                pos.Y + level.Random.NextDouble(), pos.Z + level.Random.NextDouble(), 0.0, 0.0, 0.0, []);
    }
}
