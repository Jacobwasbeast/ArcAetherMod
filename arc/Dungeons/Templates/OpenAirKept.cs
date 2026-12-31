using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons.Templates;

internal sealed class OpenAirKept : BlockChange
{
    private OpenAirKept()
    {
    }

    internal static OpenAirKept Rule { get; } = new();

    internal override BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state) =>
        level.IsEmptyBlock(pos) ? null : state;
}
