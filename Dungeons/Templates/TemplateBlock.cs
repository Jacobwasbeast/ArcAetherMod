using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcAether.Dungeons.Templates;

internal readonly record struct TemplateBlock(BlockPos Pos, BlockState State, bool IsFlooded);
