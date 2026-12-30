using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Furniture;

public sealed class SkyrootBedBlock : BedBlock
{
    private SkyrootBedBlock() : base(DyeColor.Cyan)
    {
    }

    internal static SkyrootBedBlock Make()
    {
        Block cyan = Family.Get(DyeColor.Cyan);
        var bed = new SkyrootBedBlock();
        Family.Add(DyeColor.Cyan, cyan);
        return bed;
    }

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        var bed = new SkyrootBedBlockEntity();
        bed.SetLevel(level);
        return bed;
    }
}
