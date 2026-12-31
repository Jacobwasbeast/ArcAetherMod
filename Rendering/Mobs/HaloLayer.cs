using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class HaloLayer : RenderLayer
{
    private const string Wearer = "KingPhygieBoo";
    private const int Additive = 1;
    private const float FullBright = 61680.0f;

    private readonly CreatureRenderer _renderer;
    private readonly HaloModel _halo = new("phyg_halo");
    private readonly ResourceLocation _texture = new(AetherMod.Id, "models/perks/halo");

    internal HaloLayer(CreatureRenderer renderer) => _renderer = renderer;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (!entity.HasCustomName() || entity.GetCustomName() != Wearer)
            return;
        _renderer.BindTexture(_texture);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(Additive, Additive);
        GlStateManager.MultiTexCoord2f(FullBright, 0.0f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        _halo.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
        _renderer.SetLightColor(entity);
        GlStateManager.DisableBlend();
    }

    public override bool ColorsOnDamage() => false;
}
