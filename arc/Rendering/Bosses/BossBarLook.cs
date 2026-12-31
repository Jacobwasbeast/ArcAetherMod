using ConsolesForever.Core;

namespace ArcAether.Rendering.Bosses;

internal sealed class BossBarLook
{
    internal BossBarLook(string boss)
    {
        Front = new ResourceLocation(AetherMod.Id, "gui/sprites/boss_bar/" + boss);
        Back = new ResourceLocation(AetherMod.Id, "gui/sprites/boss_bar/" + boss + "_background");
    }

    internal ResourceLocation Front { get; }

    internal ResourceLocation Back { get; }
}
