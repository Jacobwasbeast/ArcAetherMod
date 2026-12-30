using ArcAether.Mobs.Moas;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcAether.Rendering.Mobs;

internal sealed class MoaModel : BirdModel
{
    internal MoaModel(string shape) : base(shape)
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity,
            skinAdjustments);
        var moa = (Moa)entity;
        bool areLegsTucked = moa.IsSitting && moa.IsGrounded;
        RightLeg.Hidden = areLegsTucked;
        LeftLeg.Hidden = areLegsTucked;
        Jaw.XRot = moa.IsSitting ? 0.0f : OpenJaw;
    }
}
