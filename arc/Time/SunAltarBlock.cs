using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcAether.Time;

public sealed class SunAltarBlock : BaseEntityBlock
{
    internal SunAltarBlock() : base(Material.Metal) => DerivedInit();

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!level.IsClientSide && player is ServerPlayer user &&
            level.GetBlockEntity(pos) is SunAltarBlockEntity altar)
            SunAltars.Open(user, altar);
        return true;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (itemInstance.HasCustomHoverName() && level.GetBlockEntity(pos) is SunAltarBlockEntity altar)
            altar.TakeName(itemInstance);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => new SunAltarBlockEntity();
}
