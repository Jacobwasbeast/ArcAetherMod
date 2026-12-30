using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcAether.Ground;

public sealed class AetherPathBlock : GrassPathBlock
{
    internal AetherPathBlock() => MaterialColor = MaterialColor.TerracottaCyan;

    public override Item GetResource(BlockState state, Random random, int lootBonus) =>
        Item.ByBlock(AetherGround.Dirt);
}
