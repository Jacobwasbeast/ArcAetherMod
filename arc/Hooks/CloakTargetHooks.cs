using Arc;
using ArcAether.Accessories;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(Level))]
public static class CloakTargetHooks
{
    private const string Search = "GetNearestAttackablePlayer(double,double,double,double,double," +
        "RangeModifier,ConsolesForever.Util.Predicate`1<ConsolesForever.Entities.Entity>)";

    [WrapCall(Search, "Player::HasInvisiblePrivilege")]
    public static bool Seeking(Player receiver, ref uint result)
    {
        if (!InvisibilityCloak.HidesFrom(receiver, null))
            return true;
        result = 1;
        return false;
    }
}
