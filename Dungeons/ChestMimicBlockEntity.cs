using ConsolesForever.Blocks.BlockEntities;

namespace ArcAether.Dungeons;

public sealed class ChestMimicBlockEntity : BlockEntity
{
    public override ulong GetType() => AetherDungeons.ChestMimicType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ChestMimicBlockEntity();
        Clone(copy);
        return copy;
    }
}
