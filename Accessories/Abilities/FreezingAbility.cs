using ArcAether.Freezing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories.Abilities;

internal sealed class FreezingAbility : AccessoryAbility
{
    private const int BlocksPerWear = 3;

    internal override bool CoolsFeet => true;

    internal override void Tick(Player wearer, ItemInstance stack)
    {
        if (wearer.Level.IsClientSide || wearer.Abilities.Flying || wearer.IsSpectator() || wearer.IsInWater() ||
            wearer.IsInLava())
            return;
        var feet = new BlockPos(wearer);
        int frozen = 0;
        foreach (BlockPos offset in FrostReach.Wearer.Offsets)
            if (Frost.FreezeSource(wearer.Level, feet.Offset(offset)))
                ++frozen;
        if (frozen >= BlocksPerWear)
            stack.HurtAndBreak(frozen / BlocksPerWear, wearer);
    }
}
