using ArcAether.Ground;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons.Templates;

internal sealed class DoubledDrops : BlockChange
{
    private DoubledDrops()
    {
    }

    internal static DoubledDrops Rule { get; } = new();

    internal override BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state) =>
        state.HasProperty(DoubleDrops.Property) ? state.SetValue(DoubleDrops.Property, true) : state;
}
