using System;
using ConsolesForever.Entities;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Armour;

internal sealed class NeptuneArmour : ArmourAbility
{
    private const float Push = 0.04f;
    private const float Boost = 0.4f;
    private const float SinkingShare = 0.5f;
    private const int MostStrider = 3;

    internal override void Tick(LivingEntity wearer)
    {
        if (!WornArmour.Steers(wearer) || !wearer.IsInWaterOrBubble())
            return;
        float boost = Boost * (1 + Math.Min(EnchantmentHelper.GetDepthStrider(wearer), MostStrider));
        if (wearer.IsSwimming() && wearer.Yd < 0.0)
            boost *= SinkingShare;
        boost *= WearerMotion.Of(wearer).Deepen();
        wearer.MoveRelative(wearer.Xxa, wearer.Yya, wearer.Zza, Push * boost);
        if (wearer.IsSwimming() || wearer.Yd > 0.0 || wearer.IsSneaking())
            wearer.Move(MoverType.Self, 0.0, wearer.Yd * boost, 0.0, false);
    }
}
