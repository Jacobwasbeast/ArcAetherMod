using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class HaloModel : ShapeModel
{
    private readonly ModelPart _halo;

    internal HaloModel(string shape) : base(shape, null)
    {
        _halo = Part("halo");
        Young = false;
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        _halo.XRot = headPitch * Mth.DegToRad;
        _halo.YRot = netHeadYaw * Mth.DegToRad;
    }
}
