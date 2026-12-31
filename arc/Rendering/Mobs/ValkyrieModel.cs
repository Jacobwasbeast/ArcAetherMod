using System;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class ValkyrieModel : ShapeModel
{
    private const float RightShoulder = -4.0f;
    private const float LeftShoulder = 5.0f;
    private const float ShoulderReach = 5.0f;
    private const float Twist = 0.2f;
    private const float ChopLift = 1.2f;
    private const float ChopTilt = 0.75f;
    private const float RestingLook = 0.7f;
    private const float ChopRoll = -0.4f;

    private readonly ModelPart _head;
    private readonly ModelPart _body;
    private readonly ModelPart _rightArm;
    private readonly ModelPart _leftArm;
    private readonly ModelPart _rightLeg;
    private readonly ModelPart _leftLeg;

    internal ValkyrieModel() : base("valkyrie", null)
    {
        _head = Part("head");
        _body = Part("body");
        _rightArm = Part("right_arm");
        _leftArm = Part("left_arm");
        _rightLeg = Part("right_leg");
        _leftLeg = Part("left_leg");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _head.YRot = netHeadYaw * Mth.DegToRad;
        _head.XRot = headPitch * Mth.DegToRad;
        float stride = Mth.Cos(limbSwing * Stride) * limbSwingAmount;
        Rest(_rightArm, RightShoulder, -stride);
        Rest(_leftArm, LeftShoulder, stride);
        _rightLeg.XRot = stride * Swing;
        _leftLeg.XRot = -stride * Swing;
        _body.YRot = 0.0f;
        if (AttackTime > 0.0f)
            Chop();
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }

    private static void Rest(ModelPart arm, float shoulder, float stride)
    {
        arm.X = shoulder;
        arm.Z = 0.0f;
        arm.XRot = stride;
        arm.YRot = 0.0f;
        arm.ZRot = 0.0f;
    }

    private void Chop()
    {
        float turn = Mth.Sin(MathF.Sqrt(AttackTime) * MathF.PI * 2.0f) * Twist;
        _body.YRot = turn;
        _rightArm.X = -Mth.Cos(turn) * ShoulderReach;
        _rightArm.Z = Mth.Sin(turn) * ShoulderReach;
        _leftArm.X = Mth.Cos(turn) * ShoulderReach;
        _leftArm.Z = -Mth.Sin(turn) * ShoulderReach;
        _leftArm.XRot += turn;
        _leftArm.YRot = turn;
        float left = 1.0f - AttackTime;
        left *= left;
        left *= left;
        float swing = Mth.Sin(AttackTime * MathF.PI);
        _rightArm.XRot -= Mth.Sin((1.0f - left) * MathF.PI) * ChopLift +
                          swing * (RestingLook - _head.XRot) * ChopTilt;
        _rightArm.YRot = turn * 3.0f;
        _rightArm.ZRot = swing * ChopRoll;
    }
}
