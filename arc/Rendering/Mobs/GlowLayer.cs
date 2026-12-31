using System;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class GlowLayer : EyesLayer
{
    private readonly Func<LivingEntity, bool> _isShown;

    internal GlowLayer(MobRenderer renderer, string texture, Func<LivingEntity, bool> isShown)
        : base(renderer, MobTextures.Find(texture)) => _isShown = isShown;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (_isShown(entity))
            base.Render(entity, limbSwing, limbSwingAmount, partialTicks, ageInTicks, netHeadYaw, headPitch, scale,
                useDisplayList);
    }
}
