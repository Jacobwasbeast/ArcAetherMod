using System;
using ConsolesForever.Client.Models;

namespace ArcAether.Rendering.Boats;

internal sealed class BoatChestModel : Model
{
    private const int TextureSize = 128;
    private const float Scale = 0.0625f;
    private const int LidArt = 59;
    private const int BaseArt = 76;

    private readonly ModelPart _base;
    private readonly ModelPart _lid;
    private readonly ModelPart _lock;

    internal BoatChestModel()
    {
        TexWidth = TextureSize;
        TexHeight = TextureSize;
        _base = AddPart(BaseArt, 12, 8, 12, -2.0f, -5.0f, -6.0f);
        _lid = AddPart(LidArt, 12, 4, 12, -2.0f, -9.0f, -6.0f);
        _lock = AddPart(LidArt, 2, 4, 1, -1.0f, -6.0f, -1.0f);
    }

    internal void Draw()
    {
        _base.Render(Scale, true, false);
        _lid.Render(Scale, true, false);
        _lock.Render(Scale, true, false);
    }

    private ModelPart AddPart(int v, int width, int height, int depth, float x, float y, float z)
    {
        var part = new ModelPart(this, 0, v);
        part.AddBox(0.0f, 0.0f, 0.0f, width, height, depth);
        part.SetPos(x, y, z);
        part.YRot = -MathF.PI / 2.0f;
        return part;
    }
}
