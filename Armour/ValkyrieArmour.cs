using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcAether.Armour;

internal sealed class ValkyrieArmour : ArmourAbility
{
    private const int DelayTicks = 2;
    private const int MostFlightTicks = 52;
    private const float LiftPerSpeed = 0.025f;
    private const float SpeedGain = 0.25f;
    private const float MostSpeed = 15.0f;

    internal override bool StopsFallDamage => true;

    internal override void Tick(LivingEntity wearer)
    {
        if (wearer is ServerPlayer { Connection: not null } pilot)
            pilot.Connection.AboveGroundTickCount = 0;
        if (wearer is Player player && WornArmour.Steers(player) && !player.Abilities.Flying)
            Fly(player, WearerMotion.Of(player));
    }

    private static void Fly(Player player, WearerMotion motion)
    {
        if (player.OnGround || player.IsInWater() || player.IsInLava())
        {
            motion.FlightTicks = 0;
            motion.FlightSpeed = 1.0f;
            return;
        }

        if (!player.Jumping)
        {
            motion.FlightSpeed = 1.0f;
            return;
        }

        if (motion.FlightTicks >= MostFlightTicks)
            return;
        if (motion.FlightTicks > DelayTicks)
            motion.FlightSpeed = Math.Min(motion.FlightSpeed, MostSpeed) + SpeedGain;
        ++motion.FlightTicks;
        if (motion.FlightTicks > DelayTicks && motion.FlightTicks < MostFlightTicks && motion.FlightSpeed > 1.0f)
            player.Yd = LiftPerSpeed * motion.FlightSpeed;
    }
}
