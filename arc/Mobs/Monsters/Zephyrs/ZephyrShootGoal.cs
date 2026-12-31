using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Zephyrs;

internal sealed class ZephyrShootGoal : Goal
{
    private const double Range = 40.0;
    private const int WarningCharge = 10;
    private const int Rest = -40;
    private const double Muzzle = 4.0;
    private const double MuzzleRise = 0.5;
    private const float PitchSpread = 0.2f;

    private readonly Zephyr _zephyr;

    internal ZephyrShootGoal(Zephyr zephyr) => _zephyr = zephyr;

    public override string GetName() => "ZephyrShoot";

    public override bool CanUse() => _zephyr.GetTarget() != null;

    public override void Start() => _zephyr.Charge = 0;

    public override void Stop() => _zephyr.Charge = 0;

    public override void Tick()
    {
        if (_zephyr.GetTarget() is not { } target)
            return;
        if (target.DistanceToSqr(_zephyr) >= Range * Range || !_zephyr.CanSee(target))
        {
            if (_zephyr.Charge > 0)
                --_zephyr.Charge;
            return;
        }

        ++_zephyr.Charge;
        if (_zephyr.Charge == WarningCharge)
            Sound(_zephyr.GetAmbientSound());
        else if (_zephyr.Charge == Zephyr.FullCharge)
            Shoot(target);
    }

    private void Shoot(LivingEntity target)
    {
        Vec3 view = _zephyr.GetViewVector(1.0f);
        double x = _zephyr.X + view.X * Muzzle;
        double y = _zephyr.Y + _zephyr.BbHeight * 0.5 + MuzzleRise;
        double z = _zephyr.Z + view.Z * Muzzle;
        double targetY = target.Y + target.BbHeight * 0.5;
        Sound(AetherMonsters.ZephyrShoot);
        _zephyr.Level.AddEntity(new ZephyrSnowball(_zephyr, new Vec3(x, y, z),
            new Vec3(target.X - x, targetY - y, target.Z - z)));
        _zephyr.Charge = Rest;
    }

    private void Sound(SoundEvent sound)
    {
        Random random = _zephyr.GetRandom();
        _zephyr.PlaySound(sound, _zephyr.GetSoundVolume(),
            (random.NextFloat() - random.NextFloat()) * PitchSpread + 1.0f);
    }
}
