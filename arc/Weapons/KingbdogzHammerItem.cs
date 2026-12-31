using System;
using ArcAether.Gear;
using ArcAether.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Weapons;

public sealed class KingbdogzHammerItem : AetherSwordItem
{
    private const string JebName = "hammer of jeb";
    private const float Speed = 3.0f;
    private const int Cooldown = 50;

    internal KingbdogzHammerItem() : base(GearMetal.KingbdogzHammer, WeaponAbility.None)
    {
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsThrow;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (player.Field0x738.IsOnCooldown(this))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        AetherSounds.PlayThrow(level, player, AetherSounds.HammerThrow);
        if (!level.IsClientSide)
        {
            var wave = new HammerWave(level, player) { IsJeb = IsJeb(held) };
            float yaw = player.YRot * Mth.DegToRad;
            float pitch = player.XRot * Mth.DegToRad;
            wave.Shoot(-Mth.Sin(yaw) * Mth.Cos(pitch), -Mth.Sin(pitch), Mth.Cos(yaw) * Mth.Cos(pitch), Speed, 1.0f);
            level.AddEntity(wave);
            if (!player.Abilities.Instabuild)
            {
                player.Field0x738.AddCooldown(this, Cooldown);
                held.HurtAndBreak(1, player);
            }
        }

        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, held));
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    internal static bool IsJeb(ItemInstance hammer) =>
        hammer.HasCustomHoverName() &&
        string.Equals(hammer.GetHoverName(), JebName, StringComparison.OrdinalIgnoreCase);
}
