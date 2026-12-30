using ArcAether.Ground;
using ConsolesForever.Blocks;

namespace ArcAether.Building;

public sealed class QuicksoilGlassBlock : ClearBlock, ISlickBlock
{
    internal QuicksoilGlassBlock() : base("quicksoil_glass", Material.Glass, MaterialColor.ColorYellow)
    {
    }
}
