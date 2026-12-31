using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Weapons;

internal sealed class HammerDispensing : DefaultDispenseItemBehavior
{
    private const float Speed = 1.1f;

    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        Level level = blockSource.GetWorld();
        IPosition position = DispenserBlock.GetDispensePosition(blockSource);
        Direction direction = blockSource.GetBlockState().GetValue(DispenserBlock.Facing);
        var wave = new HammerWave(level) { IsJeb = KingbdogzHammerItem.IsJeb(itemInstance) };
        wave.SetPos(position.GetX(), position.GetY(), position.GetZ());
        wave.Shoot(direction.StepX, direction.StepY, direction.StepZ, Speed, 1.0f);
        level.AddEntity(wave);
        if (itemInstance.Hurt(1, level.Random))
            itemInstance.Shrink(1);
        return itemInstance;
    }

    public override void PlaySound(BlockSource blockSource, DefaultDispenseItemBehaviorOutcome outcome) =>
        blockSource.GetWorld().LevelEvent(LevelEvent.SoundDispenserProjectileLaunch, blockSource.GetPos(), 0);
}
