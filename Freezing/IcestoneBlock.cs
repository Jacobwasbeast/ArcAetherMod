using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Freezing;

public sealed class IcestoneBlock : Block
{
    internal IcestoneBlock(Material material) : base(material)
    {
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        if (Level.IsGenerating())
            return;
        foreach (BlockPos offset in FrostReach.Icestone.Offsets)
            Frost.Freeze(level, pos.Offset(offset));
    }
}
