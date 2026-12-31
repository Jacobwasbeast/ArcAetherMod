using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class WingsLayer : RenderLayer
{
    private readonly CreatureRenderer _renderer;
    private readonly ShapeModel _wings;
    private readonly ResourceLocation _texture;

    internal WingsLayer(CreatureRenderer renderer, ShapeModel wings, string texture)
    {
        _renderer = renderer;
        _wings = wings;
        _texture = MobTextures.Find(texture);
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity.IsInvisible())
            return;
        _renderer.BindTexture(_texture);
        _wings.CopyPropertiesFrom(_renderer.GetModel());
        _wings.PrepareMobModel(entity, limbSwing, limbSwingAmount, partialTicks);
        _wings.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }

    public override bool ColorsOnDamage() => true;
}
