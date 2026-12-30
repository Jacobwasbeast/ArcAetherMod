using ConsolesForever.Core;

namespace ArcAether.Portals;

internal readonly record struct PortalWait(int Ticks, bool IsInside, BlockPos Entrance);
