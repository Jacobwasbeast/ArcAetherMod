using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons.Templates;

internal abstract class BlockChange
{
    internal abstract BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state);
}
