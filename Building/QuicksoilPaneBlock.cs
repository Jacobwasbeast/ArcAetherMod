using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;

namespace ArcAether.Building;

public sealed class QuicksoilPaneBlock : ThinFenceBlock, ISlickBlock
{
    internal QuicksoilPaneBlock() : base("quicksoil_glass", "quicksoil_glass_pane_top", Material.Glass)
    {
    }
}
