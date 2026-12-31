using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Rendering.Mobs;

internal class SaddleLayer : RenderLayer
{
    private readonly CreatureRenderer _renderer;
    private readonly Model _saddle;
    private readonly ResourceLocation _texture;

    internal SaddleLayer(CreatureRenderer renderer, Model saddle, ResourceLocation texture)
    {
        _renderer = renderer;
        _saddle = saddle;
        _texture = texture;
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity is not ISaddleable saddleable || !saddleable.IsSaddled())
            return;
        _renderer.BindTexture(GetTexture(entity));
        _saddle.CopyPropertiesFrom(_renderer.GetModel());
        _saddle.PrepareMobModel(entity, limbSwing, limbSwingAmount, partialTicks);
        _saddle.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }

    public override bool ColorsOnDamage() => false;

    protected virtual ResourceLocation GetTexture(LivingEntity entity) => _texture;
}
