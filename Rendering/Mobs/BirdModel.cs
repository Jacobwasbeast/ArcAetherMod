using System;
using ArcAether.Mobs.Mounts;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal class BirdModel : ShapeModel
{
    protected const float OpenJaw = 0.35f;

    private const float WingX = 3.001f;
    private const float FlyingWingZ = 4.0f;
    private const float FoldedWingY = -3.0f;
    private const float FoldedWingZ = 3.0f;
    private const float RaisedLeg = 0.6f;

    private readonly ModelPart _head;
    private readonly ModelPart _neck;
    private readonly ModelPart _rightWing;
    private readonly ModelPart _leftWing;

    internal BirdModel(string shape) : base(shape, null)
    {
        _head = Part("head");
        _neck = Child(_head, "neck");
        Jaw = Child(_head, "jaw");
        _rightWing = Child(Part("body"), "right_wing");
        _leftWing = Child(Part("body"), "left_wing");
        RightLeg = Part("right_leg");
        LeftLeg = Part("left_leg");
        Jaw.XRot = OpenJaw;
    }

    protected ModelPart Jaw { get; }
    protected ModelPart RightLeg { get; }
    protected ModelPart LeftLeg { get; }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.XRot = headPitch * Mth.DegToRad;
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _neck.XRot = -_head.XRot;
        if (((IWingedBird)entity).IsGrounded)
        {
            float step = Mth.Cos(limbSwing * Stride) * Swing * limbSwingAmount;
            Pose(FoldedWingY, FoldedWingZ, 0.0f, 0.0f);
            RightLeg.XRot = step;
            LeftLeg.XRot = -step;
        }
        else
        {
            Pose(0.0f, FlyingWingZ, -MathF.PI * 0.5f, ageInTicks);
            RightLeg.XRot = RaisedLeg;
            LeftLeg.XRot = RaisedLeg;
        }
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }

    private void Pose(float y, float z, float pitch, float beat)
    {
        _rightWing.SetPos(-WingX, y, z);
        _leftWing.SetPos(WingX, y, z);
        _rightWing.XRot = pitch;
        _leftWing.XRot = pitch;
        _rightWing.YRot = beat;
        _leftWing.YRot = -beat;
    }
}
