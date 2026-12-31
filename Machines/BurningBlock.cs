using Arc.Api.ScreenHandler;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Machines;

public abstract class BurningBlock : BaseEntityBlock
{
    private const double CrackleOdds = 0.1;
    private const float Range = 16.0f;

    private protected BurningBlock() : base(Material.Wood)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Lit, false));
    }

    private protected abstract SoundEvent Crackle { get; }

    private protected virtual double CrackleChance => CrackleOdds;

    private protected abstract float FlameHeight { get; }

    private static BooleanProperty Lit { get; } = (BooleanProperty)BooleanProperty.Create("lit");

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!level.IsClientSide && player is ServerPlayer opener &&
            level.GetBlockEntity(pos) is BurningBlockEntity machine)
            opener.OpenHandledScreen(new MachineOpening(machine));
        return true;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (itemInstance.HasCustomHoverName() && level.GetBlockEntity(pos) is BurningBlockEntity machine)
            machine.TakeName(itemInstance);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is BurningBlockEntity machine)
        {
            Containers.DropContents(level, pos, machine);
            level.UpdateNeighbourForOutputSignal(pos, this);
        }

        base.OnRemove(level, pos, state);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) =>
        AbstractContainerMenu.GetRedstoneSignalFromBlockEntity(level.GetBlockEntity(pos));

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (!state.GetValue(Lit))
            return;
        double x = pos.X + 0.5;
        double y = pos.Y + 1.0 + random.NextFloat() * FlameHeight;
        double z = pos.Z + 0.5;
        level.AddParticle(ParticleType.ParticleSmoke, x, y, z, 0.0, 0.0, 0.0, System.Array.Empty<int>());
        AddSparks(level, x, y, z);
        if (random.NextDouble() < CrackleChance)
            level.PlayLocalSound(x, pos.Y, z, Crackle, SoundSource.Blocks, 1.0f, 1.0f, false, Range);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Lit, data != 0);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Lit) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Lit }, 1);

    internal static void SetLit(Level level, BlockPos pos, bool isLit)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is BurningBlock)
            level.SetBlock(pos, state.SetValue(Lit, isLit), (int)UpdateFlag.All, false);
    }

    private protected abstract void AddSparks(Level level, double x, double y, double z);
}
