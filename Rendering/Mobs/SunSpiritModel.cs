using System;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class SunSpiritModel : ShapeModel
{
    private const float SwayRate = 0.067f;
    private const float SpreadRate = 0.09f;
    private const float Sway = 0.05f;

    private readonly ModelPart _head;
    private readonly ModelPart _rightArm;
    private readonly ModelPart _leftArm;

    internal SunSpiritModel() : base("sun_spirit", null)
    {
        ModelPart torso = Child(Part("base"), "torso");
        _head = Child(torso, "head");
        _rightArm = Child(torso, "right_arm");
        _leftArm = Child(torso, "left_arm");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.XRot = headPitch * Mth.DegToRad;
        _head.YRot = netHeadYaw * Mth.DegToRad;
        float sway = Mth.Sin(ageInTicks * SwayRate) * Sway;
        float spread = Sway - Mth.Cos(ageInTicks * SpreadRate) * Sway;
        _rightArm.XRot = -sway;
        _rightArm.ZRot = spread;
        _leftArm.XRot = sway;
        _leftArm.ZRot = -spread;
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}
