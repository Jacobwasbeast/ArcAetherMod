using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;

namespace ArcAether.Mobs.Mounts;

internal sealed class Reins
{
    private const float SidewaysShare = 0.5f;
    private const float BackwardsShare = 0.25f;
    private const float PitchShare = 0.5f;
    private const float FullTurn = 360.0f;
    private const double SwimLift = 0.04;
    private const double JumpBoost = 0.1;

    private bool _isLeaping;

    internal void EndLeap() => _isLeaping = false;

    internal void Face(Mob mount, LivingEntity rider)
    {
        mount.SetRot(rider.YRot % FullTurn, rider.XRot * PitchShare % FullTurn);
        mount.YRotO = mount.YRot;
        mount.YBodyRot = mount.YRot;
        mount.YHeadRot = mount.YRot;
    }

    internal bool Leap(Mob mount, double speed)
    {
        if (_isLeaping)
        {
            if (mount.IsInWater() || mount.IsInLava())
                mount.Yd += SwimLift;
            return false;
        }

        _isLeaping = true;
        mount.Yd = speed * mount.GetBlockJumpFactor();
        if (mount.HasEffect(MobEffects.Jump))
            mount.Yd += JumpBoost * (mount.GetEffect(MobEffects.Jump).Amplifier + 1);
        mount.HasImpulse = true;
        return true;
    }

    internal bool Steer(Mob mount, LivingEntity rider, float speed, out float strafe, out float forward)
    {
        strafe = rider.Xxa * SidewaysShare;
        forward = rider.Zza > 0.0f ? rider.Zza : rider.Zza * BackwardsShare;
        if (mount.IsControlledByLocalInstance())
        {
            mount.SetSpeed(speed);
            return true;
        }

        if (rider is Player)
        {
            mount.Xd = 0.0;
            mount.Yd = 0.0;
            mount.Zd = 0.0;
        }

        return false;
    }
}
