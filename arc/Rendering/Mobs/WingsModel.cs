using System;
using ArcAether.Mobs.Mounts;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcAether.Rendering.Mobs;

internal sealed class WingsModel : ShapeModel
{
    private const float QuarterTurn = MathF.PI / 2.0f;

    private readonly ModelPart _leftInner;
    private readonly ModelPart _leftOuter;
    private readonly ModelPart _rightInner;
    private readonly ModelPart _rightOuter;
    private float _spread;

    internal WingsModel(string shape) : base(shape, null)
    {
        _leftInner = Part("left_wing_inner");
        _leftOuter = Child(_leftInner, "left_wing_outer");
        _rightInner = Part("right_wing_inner");
        _rightOuter = Child(_rightInner, "right_wing_outer");
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks) => _spread = ((WingedAnimal)entity).Wings.GetSpread(partialTicks);

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        float angle = WingBeat.GetAngle(_spread, ageInTicks);
        float bend = MathF.Acos(_spread);
        _leftInner.ZRot = bend - angle - QuarterTurn;
        _leftOuter.ZRot = -bend - angle - QuarterTurn - _leftInner.ZRot;
        _rightInner.ZRot = -_leftInner.ZRot;
        _rightOuter.ZRot = -_leftOuter.ZRot;
    }
}
