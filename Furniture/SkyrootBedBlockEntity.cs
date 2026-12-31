using ConsolesForever.Blocks.BlockEntities;

namespace ArcAether.Furniture;

public sealed class SkyrootBedBlockEntity : BlockEntity
{
    public override ulong GetType() => SkyrootFurniture.BedType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SkyrootBedBlockEntity();
        Clone(copy);
        return copy;
    }
}
