using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;

namespace ArcAether.Dungeons;

internal sealed class DungeonStone
{
    private readonly DoorwayBlock _doorway;
    private readonly TreasureDoorwayBlock _treasureDoorway;

    internal DungeonStone(Block open, Block locked, DoorwayBlock doorway, TreasureDoorwayBlock treasureDoorway)
    {
        Open = open;
        Locked = locked;
        _doorway = doorway;
        _treasureDoorway = treasureDoorway;
    }

    internal Block Open { get; }

    internal Block Locked { get; }

    internal BlockState Unlock(BlockState state)
    {
        Block block = state.GetBlock();
        if (block == Locked || block is TrappedBlock trap && trap.Facade == Locked)
            return Open.DefaultBlockState;
        if (block == _doorway)
            return Blocks.Air.DefaultBlockState;
        return block == _treasureDoorway
            ? SkyrootWood.Trapdoor.DefaultBlockState.SetValue(TrapDoorBlock.Facing,
                state.GetValue(TreasureDoorwayBlock.Facing))
            : null;
    }
}
