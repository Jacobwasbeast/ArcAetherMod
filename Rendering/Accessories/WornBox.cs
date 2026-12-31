using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;

namespace ArcAether.Rendering.Accessories;

internal sealed class WornBox : Model
{
    internal const float Pixel = 0.0625f;

    private readonly ModelPart _box;

    internal WornBox(int textureWidth, int textureHeight, float x, float y, float z, int width, int height, int depth,
        float inflation, bool isMirrored = false)
    {
        TexWidth = textureWidth;
        TexHeight = textureHeight;
        _box = new ModelPart(this, 0, 0) { Mirrored = isMirrored };
        _box.AddBox(x, y, z, width, height, depth, inflation);
    }

    internal void DrawOn(ModelPart limb)
    {
        GlStateManager.PushMatrix();
        limb.TranslateTo(Pixel);
        _box.Render(Pixel, true, false);
        GlStateManager.PopMatrix();
    }
}
