using ArcAether.Food;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.GameRules;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Plants;

internal sealed class FoxPickBerriesGoal : MoveToBlockGoal
{
    private const double Speed = 1.2;
    private const int Range = 12;
    private const int VerticalStart = 1;
    private const double Reach = 2.0;
    private const int PickTicks = 40;
    private const int PathTicks = 100;
    private const int MostExtraBerries = 2;
    private const float SniffChance = 0.05f;

    private readonly Fox _fox;

    private int _ticksWaited;

    internal FoxPickBerriesGoal(Fox fox) : base(fox, Speed, Range, VerticalStart, Reach) => _fox = fox;

    public override string GetName() => "FoxPickBerries";

    public override bool CanUse() => !_fox.IsSleeping() && base.CanUse();

    public override void Start()
    {
        _ticksWaited = 0;
        _fox.SetSitting(false);
        base.Start();
    }

    public override void Tick()
    {
        if (!ReachedTarget)
        {
            if (_fox.GetRandom().NextFloat() < SniffChance)
                _fox.PlaySound(SoundEvents.FoxSniff, 1.0f, 1.0f);
        }
        else if (++_ticksWaited > PickTicks)
            Pick(_fox.Level);

        base.Tick();
    }

    public override bool ShouldRecalculatePath() => TicksStayingStill % PathTicks == 0;

    public override bool IsValidTarget(Level level, BlockPos pos) =>
        level.GetBlockState(pos).GetBlock() == AetherPlants.BerryBush;

    private void Pick(Level level)
    {
        BlockState state = level.GetBlockState(BlockPos);
        if (state.GetBlock() != AetherPlants.BerryBush ||
            !level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing))
            return;
        int count = 1 + level.Random.NextInt(MostExtraBerries + 1);
        if (level.GetBlock(BlockPos.Below()) == AetherGround.EnchantedGrass)
            ++count;
        if (_fox.GetItemSlot(EquipmentSlot.Mainhand).IsEmpty())
        {
            _fox.SetItemSlot(EquipmentSlot.Mainhand, new ItemInstance(AetherFoods.BlueBerry));
            --count;
        }

        if (count > 0)
            Block.PopResource(level, BlockPos, new ItemInstance(AetherFoods.BlueBerry, count));
        _fox.PlaySound(SoundEvents.SweetBerryBushPickBerries, 1.0f, 1.0f);
        level.SetBlock(BlockPos, AetherPlants.BerryBushStem.Matching(state), (int)UpdateFlag.Clients, false);
    }
}
