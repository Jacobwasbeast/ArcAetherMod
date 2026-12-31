using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class ZephyrVeilLayer : RenderLayer
{
    private const int SourceAlpha = 4;
    private const int InverseSourceAlpha = 5;

    private static readonly ResourceLocation s_texture = MobTextures.Find("zephyr/zephyr_layer");

    private readonly ZephyrRenderer _renderer;

    internal ZephyrVeilLayer(ZephyrRenderer renderer) => _renderer = renderer;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity.IsInvisible())
            return;
        _renderer.BindTexture(s_texture);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, InverseSourceAlpha);
        _renderer.GetModel().Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale,
            useDisplayList);
        GlStateManager.DisableBlend();
    }

    public override bool ColorsOnDamage() => true;
}
