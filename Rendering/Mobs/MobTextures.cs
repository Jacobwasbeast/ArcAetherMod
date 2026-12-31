using ConsolesForever.Core;

namespace ArcAether.Rendering.Mobs;

internal static class MobTextures
{
    internal static ResourceLocation Find(string name) => new(AetherMod.Id, "entity/mobs/" + name);
}
