using ConsolesForever.Core;

namespace ArcAether.Rendering.Accessories;

internal static class AccessoryTexture
{
    internal static ResourceLocation Of(string folder, string name) =>
        new(AetherMod.Id, "models/accessory/" + folder + "/" + name + "_accessory");
}
