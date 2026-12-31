using ArcAether.Mobs.Monsters.Valkyries;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class ValkyrieWingsModel : ShapeModel
{
    private const float RestingBeat = 0.15f;
    private const float FlyingBeat = 0.75f;
    private const float RestingSpread = 8.0f;
    private const float FlyingSpread = 3.0f;
    private const float SweepShare = 6.0f;
    private const float Sweep = 0.2f;
    private const float Droop = 0.125f;

    private readonly ModelPart _left;
    private readonly ModelPart _right;

    internal ValkyrieWingsModel() : base("valkyrie_wings", null)
    {
        _left = Part("left_wing");
        _right = Part("right_wing");
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        bool isGrounded = ((IValkyrie)entity).Flight.IsGrounded;
        float beat = ageInTicks * (isGrounded ? RestingBeat : FlyingBeat);
        _left.YRot = Mth.Sin(beat) / SweepShare - Sweep;
        _left.ZRot = Mth.Cos(beat) / (isGrounded ? RestingSpread : FlyingSpread) - Droop;
        _right.YRot = -_left.YRot;
        _right.ZRot = -_left.ZRot;
    }
}
