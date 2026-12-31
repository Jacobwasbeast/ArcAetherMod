using ArcAether.Mobs.Monsters.Dungeons;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class SentryEyeLayer : EyesLayer
{
    internal SentryEyeLayer(MobRenderer renderer) : base(renderer, MobTextures.Find("sentry/eye"))
    {
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (((Sentry)entity).IsAwake)
            base.Render(entity, limbSwing, limbSwingAmount, partialTicks, ageInTicks, netHeadYaw, headPitch, scale,
                useDisplayList);
    }
}
