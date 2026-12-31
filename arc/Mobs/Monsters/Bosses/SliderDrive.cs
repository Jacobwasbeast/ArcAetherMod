using System;
using ArcAether.Combat;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class SliderDrive
{
    private const int DecisionInterval = 2;
    private const int ClimbOdds = 3;
    private const double RetreatRange = 1.5;
    private const double RetreatDistance = 2.0;
    private const double RamReach = 0.1;
    private const double RammingSpeed = 0.08;
    private const float RamDamage = 6.0f;
    private const double Shove = 4.0;
    private const double Lift = 0.25;
    private const int RestAfterRam = 20;
    private const float TopSpeed = 2.5f;
    private const float SlowestGain = 400.0f / 30000.0f;

    private readonly Slider _slider;
    private readonly SliderCrusher _crusher;
    private Direction _direction;
    private Vec3 _waypoint;
    private Vec3 _goal;
    private float _speed;
    private int _delay;
    private int _ramCooldown;
    private bool _isMoving;
    private bool _isRamming;

    internal SliderDrive(Slider slider)
    {
        _slider = slider;
        _crusher = new SliderCrusher(slider);
        _delay = PickDelay();
    }

    private bool IsAboutToMove => _delay == 1;

    private bool IsHeadingUpOrDown => _direction != null && _direction.Axis == DirectionAxis.Y;

    internal void Tick()
    {
        if (_slider.IsAwake && _slider.IsAlive())
        {
            if ((_slider.TickCount + _slider.Id) % DecisionInterval == 0)
                Decide();
            if (_isRamming)
                Ram();
            if (_isMoving)
                Advance();
        }

        if (_delay > 0)
            _delay--;
        if (_ramCooldown > 0)
            _ramCooldown--;
    }

    internal void Reset()
    {
        _isRamming = false;
        _ramCooldown = 0;
        _direction = null;
        Halt();
    }

    private void Decide()
    {
        if (_isMoving && (!FindGoal() || _slider.HorizontalCollision || _slider.VerticalCollision))
            Halt();
        _isRamming = _ramCooldown <= 0 || Speed > RammingSpeed;
        if (_crusher.Crush())
        {
            _slider.Boom(DungeonBosses.SliderCollide);
            _delay = PickDelay();
            Stop();
        }

        if (IsAboutToMove && _ramCooldown > 0)
            BackOff();
        if (IsAboutToMove && _waypoint == null && !IsHeadingUpOrDown && _slider.Random.NextInt(ClimbOdds) == 0)
            AlignHeight();
        if (IsAboutToMove && _direction != null && !IsHeadingUpOrDown)
            AvoidWall();
        if (!_isMoving && FindGoal())
            Begin();
    }

    private bool FindGoal()
    {
        if (_delay > 0)
            return false;
        _goal = _waypoint ?? FindTarget();
        return _goal != null;
    }

    private void BackOff()
    {
        if (_slider.GetTarget() is not { } target)
            return;
        AABB near = _slider.BoundingBox.Grow(RetreatRange, RetreatRange, RetreatRange);
        if (!near.Contains(new Vec3(target.X, target.Y, target.Z)))
            return;
        Direction away = SliderPath.FindDirection(_slider.X - target.X, 0.0, _slider.Z - target.Z);
        _waypoint = new Vec3(_slider.X + away.StepX * RetreatDistance, _slider.Y,
            _slider.Z + away.StepZ * RetreatDistance);
    }

    private void AlignHeight()
    {
        if (FindTarget() is not { } target)
            return;
        Direction direction = _slider.Y > target.Y ? Direction.Down : Direction.UP;
        AABB path = _slider.BoundingBox.Expand(target.X - _slider.X, 0.0, target.Z - _slider.Z);
        path = SliderPath.FindSpaceBeside(path, direction);
        if (SliderPath.IsLayerBlocked(_slider.Level, path, Mth.Floor(target.Y)))
            return;
        _direction = direction;
        _waypoint = new Vec3(_slider.X, direction == Direction.UP ? Math.Max(target.Y, _slider.Y + 1.0) : target.Y,
            _slider.Z);
    }

    private void AvoidWall()
    {
        if ((_waypoint ?? FindTarget()) is not { } goal)
            return;
        Direction direction =
            SliderPath.FindDirection(goal.X - _slider.X, goal.Y - _slider.Y, goal.Z - _slider.Z);
        AABB space = SliderPath.FindSpaceBeside(_slider.BoundingBox, direction);
        int y = Mth.Floor(space.MinY);
        int top = Mth.Ceil(space.MaxY - 1.0);
        bool isBlocked = false;
        for (int layer = y; layer <= top && !isBlocked; layer++)
            isBlocked = SliderPath.IsLayerBlocked(_slider.Level, space, layer);
        if (!isBlocked)
            return;
        do
            y++;
        while (SliderPath.IsLayerBlocked(_slider.Level, space, y));
        _waypoint = new Vec3(_slider.X, y, _slider.Z);
        _direction = Direction.UP;
    }

    private void Begin()
    {
        _isMoving = true;
        _direction = null;
        _slider.Boom(DungeonBosses.SliderMove);
    }

    private void Advance()
    {
        _direction ??= SliderPath.FindDirection(_goal.X - _slider.X, _goal.Y - _slider.Y, _goal.Z - _slider.Z);
        double left = (_goal.X - _slider.X) * _direction.StepX + (_goal.Y - _slider.Y) * _direction.StepY +
                      (_goal.Z - _slider.Z) * _direction.StepZ;
        if (left <= 0.0)
        {
            Halt();
            return;
        }

        _speed = Math.Min(TopSpeed, _speed + FindGain());
        _slider.Xd = _direction.StepX * _speed;
        _slider.Yd = _direction.StepY * _speed;
        _slider.Zd = _direction.StepZ * _speed;
    }

    private void Ram()
    {
        AABB reach = _slider.BoundingBox.Grow(RamReach, RamReach, RamReach);
        foreach (Entity entity in _slider.Level.GetEntities(_slider, reach, null))
        {
            if (entity is LivingEntity victim && victim.Hurt(new AetherStrike("crush", _slider, _slider), RamDamage))
                Hit(victim);
            else if (entity is not Slider and not Player { Abilities.Instabuild: true })
                Fling(entity, _slider.Xd, _slider.Yd, _slider.Zd);
        }
    }

    private void Hit(LivingEntity victim)
    {
        if (victim is Player player && player.IsBlocking())
            player.DisableShield(true);
        Fling(victim, victim.Xd, victim.Yd, victim.Zd);
        _delay = PickDelay();
        _ramCooldown = RestAfterRam;
        _direction = null;
        _slider.Boom(DungeonBosses.SliderCollide);
        Stop();
    }

    private void Halt()
    {
        _isMoving = false;
        _delay = PickDelay();
        _waypoint = null;
        _goal = null;
        _speed = 0.0f;
        Stop();
    }

    private void Stop()
    {
        _slider.Xd = 0.0;
        _slider.Yd = 0.0;
        _slider.Zd = 0.0;
    }

    private double Speed =>
        Math.Sqrt(_slider.Xd * _slider.Xd + _slider.Yd * _slider.Yd + _slider.Zd * _slider.Zd);

    private Vec3 FindTarget() =>
        _slider.GetTarget() is { } target ? new Vec3(target.X, target.Y, target.Z) : null;

    private float FindGain()
    {
        float health = _slider.GetHealth();
        return Math.Max(_slider.IsCritical ? 0.045f - health / 10000.0f : 0.035f - health / 30000.0f, SlowestGain);
    }

    private int PickDelay() =>
        _slider.IsCritical ? 1 + _slider.Random.NextInt(10) : 2 + _slider.Random.NextInt(14);

    private static void Fling(Entity entity, double xd, double yd, double zd)
    {
        entity.Xd = xd * Shove;
        entity.Yd = yd + Lift;
        entity.Zd = zd * Shove;
        entity.HurtMarked = true;
    }
}
