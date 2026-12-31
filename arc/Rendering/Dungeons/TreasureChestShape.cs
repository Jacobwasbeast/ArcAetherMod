using System;
using ConsolesForever.Client.Models;

namespace ArcAether.Rendering.Dungeons;

internal sealed class TreasureChestShape : Model
{
    private const int TextureSize = 64;
    private const int BaseArt = 19;
    private const float Scale = 0.0625f;
    private const float LidHeight = 9.0f;
    private const int Width = 14;

    private readonly ModelPart _base;
    private readonly ModelPart _lid;

    internal TreasureChestShape()
    {
        TexWidth = TextureSize;
        TexHeight = TextureSize;
        _base = new ModelPart(this, 0, BaseArt);
        _base.AddBox(1.0f, 0.0f, 1.0f, Width, 10, Width);
        _lid = new ModelPart(this, 0, 0);
        _lid.AddBox(1.0f, 0.0f, 0.0f, Width, 5, Width);
        _lid.SetPos(0.0f, LidHeight, 1.0f);
        var latch = new ModelPart(this, 0, 0);
        latch.AddBox(7.0f, -2.0f, Width, 2, 4, 1);
        _lid.AddChild(latch);
    }

    internal void Draw(float openness, bool useDisplayList)
    {
        float closed = 1.0f - openness;
        _lid.XRot = (1.0f - closed * closed * closed) * -MathF.PI / 2.0f;
        _lid.Render(Scale, useDisplayList, false);
        _base.Render(Scale, useDisplayList, false);
    }
}
