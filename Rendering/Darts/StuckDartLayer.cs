using ArcAether.Darts;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Darts;

internal sealed class StuckDartLayer : RenderLayer
{
    private const float Pixel = 0.0625f;

    private readonly LivingEntityRenderer _renderer;
    private readonly DartKind _kind;
    private readonly int _seed;
    private readonly Random _random = new(0L);
    private Dart _dart;

    internal StuckDartLayer(LivingEntityRenderer renderer, DartKind kind, int seed)
    {
        _renderer = renderer;
        _kind = kind;
        _seed = seed;
    }

    public override bool ColorsOnDamage() => false;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        int count = _kind.Stuck.GetCount((Player)entity);
        if (count <= 0)
            return;
        if (_dart == null || _dart.Level != entity.Level)
            _dart = new Dart(entity.Level, _kind);
        _dart.SetPos(entity.X, entity.Y, entity.Z);
        _random.SetSeed((long)entity.Id * _seed);
        Lighting.TurnOff();
        for (int i = 0; i < count; ++i)
            DrawDart(_renderer.GetModel().GetRandomModelPart(_random), partialTicks);
        Lighting.TurnOn();
    }

    private void DrawDart(ModelPart part, float partialTicks)
    {
        if (part.Cubes.Count == 0)
            return;
        Cube cube = part.Cubes[_random.NextInt(part.Cubes.Count)];
        float x = _random.NextFloat();
        float y = _random.NextFloat();
        float z = _random.NextFloat();
        GlStateManager.PushMatrix();
        part.TranslateTo(Pixel);
        GlStateManager.Translatef(Mth.Lerp(x, cube.X0, cube.X1) * Pixel, Mth.Lerp(y, cube.Y0, cube.Y1) * Pixel,
            Mth.Lerp(z, cube.Z0, cube.Z1) * Pixel);
        Aim(1.0f - x * 2.0f, 1.0f - y * 2.0f, 1.0f - z * 2.0f);
        _renderer.Dispatcher.Render(_dart, 0.0, 0.0, 0.0, 0.0f, partialTicks, false, false, true, false);
        GlStateManager.PopMatrix();
    }

    private void Aim(float x, float y, float z)
    {
        _dart.YRot = StrictMathF.Atan2(x, z) * Mth.RadToDeg;
        _dart.XRot = StrictMathF.Atan2(y, Mth.Sqrt(x * x + z * z)) * Mth.RadToDeg;
        _dart.YRotO = _dart.YRot;
        _dart.XRotO = _dart.XRot;
    }
}
