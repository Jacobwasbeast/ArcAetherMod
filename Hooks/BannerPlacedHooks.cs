using Arc;
using ArcAether.Banners;
using ArcAether.Feats;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(BannerItem))]
public static class BannerPlacedHooks
{
    [Inject("UseOn", At.Return)]
    public static void Placed(BannerItem self, Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate, ref CallbackInfo ci,
        ref InteractionResult result)
    {
        if (result == InteractionResult.Success && !simulate && !level.IsClientSide &&
            SwetBanner.Is(player.GetItemInHand(hand)))
            AetherFeats.SwetsWarded.Give(player);
    }
}
