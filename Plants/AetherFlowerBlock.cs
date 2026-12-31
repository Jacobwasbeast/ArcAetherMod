using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcAether.Plants;

public sealed class AetherFlowerBlock : AetherPlantBlock
{
    private static readonly AABB s_flower = AABB.NewPermanent(0.3125, 0.0, 0.3125, 0.6875, 0.625, 0.6875);

    internal AetherFlowerBlock() : base(s_flower) => SetTicking(false);

    public override BlockOffsetType GetOffsetType() => BlockOffsetType.XZ;
}
