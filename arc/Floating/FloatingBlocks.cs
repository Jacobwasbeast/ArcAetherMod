using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ConsolesForever.Levels;

namespace ArcAether.Floating;

internal static class FloatingBlocks
{
    private const float Size = 0.98f;
    private const int TrackedBlocks = 160;
    private const int TicksPerUpdate = 20;

    internal static EntityType<FloatingBlockEntity> Type { get; private set; }

    internal static void Register()
    {
        Type = Registry.Register(Registry.EntityTypes, AetherMod.Id + ":floating_block",
            ArcEntityTypeBuilder.Create(SpawnGroup.Misc, (EntityType<FloatingBlockEntity> type, Level level) =>
                    new FloatingBlockEntity(level))
                .Dimensions(EntityDimensions.Fixed(Size, Size)).TrackRangeBlocks(TrackedBlocks)
                .TrackedUpdateRate(TicksPerUpdate).ForceTrackedVelocityUpdates(true).Build());
        FloatingBlockEntity.DefineData();
    }
}
