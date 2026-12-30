using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;

namespace ArcAether.Building;

public class ClearBlock : HalfTransparentBlock
{
    internal ClearBlock(string name, Material material, MaterialColor color) : base(name, material, false, color)
    {
        DerivedInit();
    }

    public override bool IsViewBlocking(BlockState state) => false;
}
