using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;

namespace ArcAether.Rendering.Projectiles;

internal sealed class CrystalModel : ShapeModel
{
    private const float DegreesPerTick = 36.0f;
    private const float ModelScale = 0.0625f;

    private readonly ModelPart _pitching;
    private readonly ModelPart _turning;
    private readonly ModelPart _rolling;

    internal CrystalModel() : base("crystal", null)
    {
        _pitching = Part("crystal_1");
        _turning = Part("crystal_2");
        _rolling = Part("crystal_3");
    }

    internal void Spin(float ticks)
    {
        float turn = ticks * DegreesPerTick;
        GlStateManager.Rotatef(turn, 1.0f, 0.0f, 0.0f);
        _pitching.Render(ModelScale, false, false);
        GlStateManager.Rotatef(turn, 0.0f, 1.0f, 0.0f);
        _turning.Render(ModelScale, false, false);
        GlStateManager.Rotatef(turn, 0.0f, 0.0f, 1.0f);
        _rolling.Render(ModelScale, false, false);
    }
}
