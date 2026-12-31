using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Dungeons.Templates;

internal sealed class ExistingBlocksKept : BlockChange
{
    private readonly Tag<Block> _kept;

    internal ExistingBlocksKept(string tag) => _kept = TagRegistry.Block(AetherRegistry.Id(tag));

    internal override BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state) =>
        _kept.Contains(level.GetBlockState(pos).GetBlock()) ? null : state;
}
