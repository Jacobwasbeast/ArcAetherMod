using ConsolesForever.Core;

namespace ArcAether.Rendering.LifeShards;

internal sealed class HeartSprites
{
    private readonly ResourceLocation _full;
    private readonly ResourceLocation _fullBlinking;
    private readonly ResourceLocation _half;
    private readonly ResourceLocation _halfBlinking;

    internal HeartSprites(string name)
    {
        _full = Find(name + "_full");
        _fullBlinking = Find(name + "_full_blinking");
        _half = Find(name + "_half");
        _halfBlinking = Find(name + "_half_blinking");
    }

    internal ResourceLocation Get(bool isHalf, bool isBlinking) =>
        isHalf ? isBlinking ? _halfBlinking : _half : isBlinking ? _fullBlinking : _full;

    private static ResourceLocation Find(string name) => new(AetherMod.Id, "gui/sprites/hud/heart/" + name);
}
