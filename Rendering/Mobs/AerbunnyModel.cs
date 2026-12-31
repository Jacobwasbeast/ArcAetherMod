using ArcAether.Mobs.Animals;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class AerbunnyModel : ShapeModel
{
    private const float HindSwing = 1.2f;
    private const float PuffGrowth = 0.5f / 20.0f;

    private readonly ModelPart _head;
    private readonly ModelPart _body;
    private readonly ModelPart _puff;
    private readonly ModelPart[] _frontLegs;
    private readonly ModelPart[] _backLegs;

    private float _puffScale = 1.0f;

    internal AerbunnyModel() : base("aerbunny", null)
    {
        _head = Part("head");
        _body = Part("body");
        _puff = Part("puff");
        _frontLegs = new[] { Child(_body, "right_front_leg"), Child(_body, "left_front_leg") };
        _backLegs = new[] { Child(_body, "right_back_leg"), Child(_body, "left_back_leg") };
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks) => _puffScale = 1.0f + ((Aerbunny)entity).GetPuffs(partialTicks) * PuffGrowth;

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.XRot = headPitch * Mth.DegToRad;
        _head.YRot = netHeadYaw * Mth.DegToRad;
        float step = Mth.Cos(limbSwing * Stride) * limbSwingAmount;
        foreach (ModelPart leg in _frontLegs)
            leg.XRot = step - _body.XRot;
        foreach (ModelPart leg in _backLegs)
            leg.XRot = -step * HindSwing - _body.XRot;
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity, NoAdjustments);
        _head.Render(scale, useDisplayList, false);
        _body.Render(scale, useDisplayList, false);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(_puffScale, _puffScale, _puffScale);
        _puff.Render(scale, useDisplayList, false);
        GlStateManager.PopMatrix();
    }
}
