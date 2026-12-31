using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Animals;

internal sealed class CruiseControl : MoveControl
{
    private const float QuarterTurn = 90.0f;
    private const float PitchStep = 0.2f;
    private const float HeadingStep = 0.5f;
    private const float Speed = 0.2f;
    private const int LookAhead = 6;
    private const float SlackLeash = 6.0f;
    private const float LongestLeash = 10.0f;
    private const double LeashPull = 0.4;

    private readonly Aerwhale _whale;

    internal CruiseControl(Aerwhale whale) : base(whale) => _whale = whale;

    public override void Tick()
    {
        double x = WantedX - _whale.X;
        double y = WantedY - _whale.Y;
        double z = WantedZ - _whale.Z;
        double distance = Math.Sqrt(x * x + z * z);
        if (IsBlocked(new Vec3(x, y, z).Normalize()))
            Operation = MoveControlOperation.Wait;
        float pitch = Approach(_whale.Pitch, (float)Math.Atan2(y, distance) * Mth.RadToDeg, PitchStep);
        float heading = Approach(_whale.Heading + QuarterTurn, (float)Math.Atan2(z, x) * Mth.RadToDeg, HeadingStep);
        _whale.Head(pitch, heading - QuarterTurn);
        _whale.Xd = Speed * Mth.Cos(heading * Mth.DegToRad);
        _whale.Yd = Speed * Mth.Sin(pitch * Mth.DegToRad);
        _whale.Zd = Speed * Mth.Sin(heading * Mth.DegToRad);
        if (_whale.GetLeashHolder() is { } holder && holder.Level == _whale.Level)
            FollowLeash(holder);
    }

    private static float Approach(float from, float to, float step) =>
        from + Math.Clamp(Mth.WrapDegrees(to - from), -step, step);

    private static double GetPull(double share) => Math.CopySign(share * share * LeashPull, share);

    private void FollowLeash(Entity holder)
    {
        float distance = _whale.DistanceTo(holder);
        if (distance > LongestLeash)
        {
            _whale.DropLeash(true, true);
            return;
        }

        if (distance <= SlackLeash)
            return;
        _whale.Xd += GetPull((holder.X - _whale.X) / distance);
        _whale.Yd += GetPull((holder.Y - _whale.Y) / distance);
        _whale.Zd += GetPull((holder.Z - _whale.Z) / distance);
    }

    private bool IsBlocked(Vec3 course)
    {
        AABB bounds = _whale.BoundingBox;
        for (int i = 0; i < LookAhead; i++)
        {
            bounds = bounds.Move(course.X, course.Y, course.Z);
            if (_whale.Level.GetCollisionAABBs(_whale, bounds, false, false, false).Count > 0)
                return true;
        }

        return false;
    }
}
