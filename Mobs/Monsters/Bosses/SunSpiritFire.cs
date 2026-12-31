using ArcAether.Crystals;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class SunSpiritFire
{
    private const int CrystalPause = 98;
    private const int FirePause = 68;
    private const int CrystalsPerIce = 5;
    private const int FireDrop = 3;
    private const int DryReach = 9;
    private const int DryDepth = 3;
    private const int DryRise = 4;
    private const int Flames = 5;
    private const double FlameSpread = 0.4;
    private const double FlameSpeed = 0.1;
    private const float Loudness = 3.0f;
    private const float ShotPitch = 1.2f;
    private const float PitchSpread = 0.2f;

    private readonly SunSpirit _spirit;
    private readonly RoomBreaker _breaker;
    private int _crystalPause = CrystalPause;
    private int _firePause = FirePause;
    private int _untilIce = CrystalsPerIce;
    private int _dryLayer;

    internal SunSpiritFire(SunSpirit spirit)
    {
        _spirit = spirit;
        _breaker = new RoomBreaker(spirit, "sun_spirit_unbreakable");
    }

    internal void Tick()
    {
        if (_breaker.IsAllowed)
        {
            MeltWay();
            DryLayer();
        }

        if (!_spirit.IsFighting)
            return;
        if (--_crystalPause <= 0)
            ShootCrystal();
        if (--_firePause <= 0)
            LightFloor();
    }

    private void ShootCrystal()
    {
        _crystalPause = CrystalPause;
        bool isIce = --_untilIce <= 0;
        if (isIce)
            _untilIce = CrystalsPerIce;
        _spirit.PlaySound(isIce ? DungeonBosses.SunSpiritShootIce : DungeonBosses.SunSpiritShootFire, Loudness,
            _spirit.GetRandom().NextFloat() - _spirit.GetRandom().NextFloat() * PitchSpread + ShotPitch);
        _spirit.Level.AddEntity(isIce ? new IceCrystal(_spirit) : new FireCrystal(_spirit));
    }

    private void LightFloor()
    {
        _firePause = FirePause;
        Level level = _spirit.Level;
        var pos = new BlockPos(_spirit.X, _spirit.Y, _spirit.Z);
        for (int i = 0; i <= FireDrop; ++i, pos = pos.Below())
        {
            if (!level.IsEmptyBlock(pos) || level.IsEmptyBlock(pos.Below()))
                continue;
            level.SetBlockAndUpdate(pos, Blocks.Fire.DefaultBlockState);
            return;
        }
    }

    private void MeltWay()
    {
        AABB body = _spirit.BoundingBox;
        for (int y = Mth.Floor(body.MinY); y <= Mth.Floor(body.MaxY); ++y)
        for (int x = Mth.Floor(body.MinX - 1.0); x <= Mth.Floor(body.MaxX + 1.0); ++x)
        for (int z = Mth.Floor(body.MinZ - 1.0); z <= Mth.Floor(body.MaxZ + 1.0); ++z)
            if (_breaker.Smash(new BlockPos(x, y, z)))
                _spirit.Level.SendParticles(ParticleType.ParticleFlame, x + 0.5, y + 0.5, z + 0.5, Flames,
                    FlameSpread, FlameSpread, FlameSpread, FlameSpeed, System.Array.Empty<int>());
    }

    private void DryLayer()
    {
        AABB body = _spirit.BoundingBox;
        int bottom = Mth.Floor(body.MinY - DryDepth);
        int y = bottom + _dryLayer;
        _dryLayer = (_dryLayer + 1) % (Mth.Floor(body.MaxY) + DryRise - bottom + 1);
        _spirit.Evaporate(
            new BlockPos(Mth.Floor(body.MinX) - DryReach, y, Mth.Floor(body.MinZ) - DryReach),
            new BlockPos(Mth.Floor(body.MaxX) + DryReach, y, Mth.Floor(body.MaxZ) + DryReach));
    }
}
