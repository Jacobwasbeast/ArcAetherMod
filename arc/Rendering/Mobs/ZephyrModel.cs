using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class ZephyrModel : ShapeModel
{
    private const float FrontHeight = 8.0f;
    private const float BackHeight = 9.0f;
    private const float FastWave = 20.0f * Mth.DegToRad;
    private const float MiddleWave = 15.0f * Mth.DegToRad;
    private const float SlowWave = 10.0f * Mth.DegToRad;
    private const float TailSwing = 0.75f;
    private const float MiddleSwing = 0.85f;
    private const float EndSwing = 0.95f;
    private const float MiddleLead = 0.25f;
    private const float EndLead = 0.6f;

    private readonly ModelPart _rightFace;
    private readonly ModelPart _leftFace;
    private readonly ModelPart _rightFront;
    private readonly ModelPart _rightBack;
    private readonly ModelPart _leftFront;
    private readonly ModelPart _leftBack;
    private readonly ModelPart _tail;
    private readonly ModelPart _tailMiddle;
    private readonly ModelPart _tailEnd;

    internal ZephyrModel() : base("zephyr", null)
    {
        _rightFace = Part("right_face");
        _leftFace = Part("left_face");
        _rightFront = Part("body_right_side_front");
        _rightBack = Part("body_right_side_back");
        _leftFront = Part("body_left_side_front");
        _leftBack = Part("body_left_side_back");
        _tail = Part("tail_base");
        _tailMiddle = Child(_tail, "tail_middle");
        _tailEnd = Child(_tailMiddle, "tail_end");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        float wave = Mth.Sin(limbSwing * FastWave) * limbSwingAmount;
        float motion = wave * 0.5f;
        _rightFace.X = -motion * 0.5f;
        _rightFace.Y = FrontHeight - motion;
        _leftFace.X = motion * 0.5f;
        _leftFace.Y = FrontHeight + motion;
        _rightFront.Y = FrontHeight - motion * 0.5f;
        _leftFront.Y = _rightFront.Y;
        _rightBack.Y = BackHeight + motion * 0.5f;
        _leftBack.Y = _rightBack.Y;
        float turn = Mth.Sin(ageInTicks * 0.5f) * limbSwingAmount * TailSwing;
        _tail.X = wave * TailSwing;
        _tail.Y = FrontHeight - motion;
        _tail.YRot = turn;
        _tailMiddle.X = Mth.Sin(limbSwing * MiddleWave) * limbSwingAmount * MiddleSwing;
        _tailMiddle.Y = motion * 1.25f;
        _tailMiddle.YRot = turn + MiddleLead;
        _tailEnd.X = Mth.Sin(limbSwing * SlowWave) * limbSwingAmount * EndSwing;
        _tailEnd.Y = -motion;
        _tailEnd.YRot = turn + EndLead;
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}
