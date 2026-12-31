using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class SwetOuterLayer : RenderLayer
{
    private const int SourceAlpha = 4;
    private const int InverseSourceAlpha = 5;

    private readonly SwetRenderer _renderer;
    private readonly SlimeModel _shell = new(0);

    internal SwetOuterLayer(SwetRenderer renderer) => _renderer = renderer;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity.IsInvisible())
            return;
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.EnableNormalize();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, InverseSourceAlpha);
        _shell.CopyPropertiesFrom(_renderer.GetModel());
        _shell.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
        GlStateManager.DisableBlend();
        GlStateManager.DisableNormalize();
    }

    public override bool ColorsOnDamage() => true;
}
