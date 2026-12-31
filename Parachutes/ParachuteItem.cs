using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Text;

namespace ArcAether.Parachutes;

public sealed class ParachuteItem : Item
{
    private readonly ParachuteKind _kind;

    internal ParachuteItem(ParachuteKind kind, int uses)
    {
        _kind = kind;
        SetMaxStackSize(1);
        SetMaxDamage(uses - 1);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        CanOpen(tooltipData.Player) ? StringId.TooltipsUse : null;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanOpen(player))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, held));
        if (!level.IsClientSide)
            Open(level, player, held);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    internal void Open(Level level, Player player, ItemInstance stack)
    {
        var parachute = new Parachute(level, _kind);
        parachute.SetPos(player.X, player.Y - 1.0, player.Z);
        parachute.SetRot(player.YRot, 0.0f);
        parachute.Xd = player.Xd;
        parachute.Yd = player.Yd;
        parachute.Zd = player.Zd;
        if (player.IsPassenger())
            player.GetVehicle().EjectPassengers();
        level.AddEntity(parachute);
        player.StartRiding(parachute);
        Wear(player, stack);
    }

    private static bool CanOpen(Player player) => !player.OnGround && !player.IsInWater() && !player.IsInLava() &&
        !player.IsSneaking() && (!player.IsPassenger() || player.GetVehicle() is Parachute);

    private static void Wear(Player player, ItemInstance stack)
    {
        if (stack.IsDamageableItem())
        {
            stack.HurtAndBreak(1, player);
        }
        else if (!player.Abilities.Instabuild)
        {
            player.BreakItem(stack);
            stack.Shrink(1);
        }
    }
}
