using Arc.Api.Entity;

namespace ArcAether.Floating;

internal static class FloatingBlocks
{
    private const float Size = 0.98f;
    private const int Range = 160;
    private const int TicksPerUpdate = 20;

    internal static EntityType<FloatingBlockEntity> Type { get; private set; }

    internal static void Register()
    {
        Type = AetherRegistry.AddEntity<FloatingBlockEntity>("floating_block",
            (type, level) => new FloatingBlockEntity(level), Size, Range, TicksPerUpdate);
        FloatingBlockEntity.DefineData();
    }
}
