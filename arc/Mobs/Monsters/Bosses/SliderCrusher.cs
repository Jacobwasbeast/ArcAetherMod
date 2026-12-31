using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.GameRules;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class SliderCrusher
{
    private const double Reach = 0.2;
    private const float HardestBlock = 100.0f;
    private const float BlastVolume = 3.0f;

    private readonly Slider _slider;

    internal SliderCrusher(Slider slider) => _slider = slider;

    internal bool Crush()
    {
        if (!_slider.Level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing))
            return false;
        AABB box = _slider.BoundingBox.Grow(Reach, Reach, Reach);
        var min = new BlockPos(box.MinX, box.MinY, box.MinZ);
        var max = new BlockPos(box.MaxX, box.MaxY, box.MaxZ);
        if (!HasBreakable(min, max, true) || !IsHindered() || !Smash(min, max))
            return false;
        Random random = _slider.Random;
        _slider.Level.PlaySound(null, _slider.X, _slider.Y, _slider.Z, SoundEvents.GenericExplode, SoundSource.Blocks,
            BlastVolume, (0.625f + (random.NextFloat() - random.NextFloat()) * 0.2f) * 0.7f, BlastVolume * 16.0f);
        return true;
    }

    private bool IsHindered()
    {
        if (_slider.HorizontalCollision || _slider.VerticalCollision)
            return true;
        if (_slider.GetTarget() is not { } target)
            return false;
        var from = new BlockPos(target);
        var to = new BlockPos(_slider);
        return HasBreakable(
            new BlockPos(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y), Math.Min(from.Z, to.Z)),
            new BlockPos(Math.Max(from.X, to.X), Math.Max(from.Y, to.Y), Math.Max(from.Z, to.Z)), false);
    }

    private bool HasBreakable(BlockPos min, BlockPos max, bool onlyInRoom)
    {
        for (int y = max.Y; y >= min.Y; y--)
        for (int x = min.X; x <= max.X; x++)
        for (int z = min.Z; z <= max.Z; z++)
        {
            var pos = new BlockPos(x, y, z);
            if (IsBreakable(pos) && (!onlyInRoom || IsInRoom(pos)))
                return true;
        }

        return false;
    }

    private bool Smash(BlockPos min, BlockPos max)
    {
        bool hasSmashed = false;
        for (int x = min.X; x <= max.X; x++)
        for (int y = min.Y; y <= max.Y; y++)
        for (int z = min.Z; z <= max.Z; z++)
        {
            var pos = new BlockPos(x, y, z);
            if (!IsBreakable(pos) || !IsInRoom(pos))
                continue;
            hasSmashed |= _slider.Level.DestroyBlock(pos, true);
            Puffs.At(_slider.Level, pos);
        }

        return hasSmashed;
    }

    private bool IsInRoom(BlockPos pos) => _slider.Room == null || _slider.Room.Contains(pos);

    private bool IsBreakable(BlockPos pos)
    {
        BlockState state = _slider.Level.GetBlockState(pos);
        if (state.GetMaterial() == Material.Air || SliderPath.IsUnbreakable(state))
            return false;
        float hardness = state.GetDestroySpeed(_slider.Level, pos);
        return hardness is >= 0.0f and < HardestBlock;
    }
}
