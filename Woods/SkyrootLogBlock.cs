using ArcAether.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Woods;

public class SkyrootLogBlock : RotatedPillarBlockImpl
{
    private readonly MaterialColor _bark;

    internal SkyrootLogBlock(MaterialColor heart, MaterialColor bark) : base(Material.Wood, heart) => _bark = bark;

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        LeafSupport.CheckAround(level, pos);
    }

    public override MaterialColor GetMapColor(BlockState state, LevelSource levelSource, BlockPos pos) =>
        GetAxis(state) == DirectionAxis.Y ? MaterialColor : _bark;
}
