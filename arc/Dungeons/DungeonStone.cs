using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;

namespace ArcAether.Dungeons;

internal sealed class DungeonStone
{
    private readonly Block _locked;
    private readonly DoorwayBlock _doorway;
    private readonly TreasureDoorwayBlock _treasureDoorway;

    internal DungeonStone(Block open, Block locked, DoorwayBlock doorway, TreasureDoorwayBlock treasureDoorway)
    {
        Open = open;
        _locked = locked;
        _doorway = doorway;
        _treasureDoorway = treasureDoorway;
    }

    internal Block Open { get; }

    internal BlockState Unlock(BlockState state)
    {
        Block block = state.GetBlock();
        if (block == _locked)
            return Open.DefaultBlockState;
        if (block == _doorway)
            return Blocks.Air.DefaultBlockState;
        return block == _treasureDoorway
            ? SkyrootWood.Trapdoor.DefaultBlockState.SetValue(TrapDoorBlock.Facing,
                state.GetValue(TreasureDoorwayBlock.Facing))
            : null;
    }
}
