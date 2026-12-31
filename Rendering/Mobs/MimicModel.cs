using System;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class MimicModel : ShapeModel
{
    private const float Gape = 0.6f;
    private const float ChewPeriod = 10.0f;

    private readonly ModelPart _lid;
    private readonly ModelPart _leftLeg;
    private readonly ModelPart _rightLeg;

    internal MimicModel() : base("mimic", null)
    {
        _lid = Part("upper_body");
        _leftLeg = Part("left_leg");
        _rightLeg = Part("right_leg");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _lid.XRot = MathF.PI - Gape * (1.0f + Mth.Cos(ageInTicks / ChewPeriod * MathF.PI));
        _rightLeg.XRot = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
        _leftLeg.XRot = Mth.Cos(limbSwing * Stride + MathF.PI) * Swing * limbSwingAmount;
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}
