using ConsolesForever.Client.Models;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Accessories;

internal sealed class GlovePair : Model
{
    private const int TextureSize = 16;
    private const int Width = 4;
    private const int Length = 12;
    private const float Inflation = 0.5f;
    private const float WideInset = 1.0f;
    private const float SlimInset = 1.5f;

    private readonly WornBox _right;
    private readonly WornBox _left;

    private GlovePair(float inset)
    {
        _right = CreateGlove(inset - Width, false);
        _left = CreateGlove(-inset, true);
    }

    internal static GlovePair Wide { get; } = new(WideInset);

    internal static GlovePair Slim { get; } = new(SlimInset);

    internal HumanoidModel Wearer { get; set; }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Draw(true);
        Draw(false);
    }

    internal void Draw(bool isRight) =>
        (isRight ? _right : _left).DrawOn(isRight ? Wearer.RightArm : Wearer.LeftArm);

    private static WornBox CreateGlove(float x, bool isMirrored) => new(TextureSize, TextureSize, x, -2.0f, -2.0f,
        Width, Length, Width, Inflation, isMirrored);
}
