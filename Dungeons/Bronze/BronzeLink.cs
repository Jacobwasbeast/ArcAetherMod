using ArcAether.Dungeons.Layout;
using ConsolesForever.Core;

namespace ArcAether.Dungeons.Bronze;

internal sealed record BronzeLink(TemplatePiece Start, TemplatePiece End, TemplatePiece Hallway, Direction Direction);
