using ArcAether.Mobs.Animals;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcAether.Rendering.Mobs;

internal sealed class GrazingModel : FourLeggedModel
{
    private const float HeadHeight = 6.0f;
    private const float HeadDrop = 9.0f;

    private float _headPitch;

    internal GrazingModel(string shape) : base(shape, new YoungPose(false, 8.0f, 4.0f))
    {
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        var sheepuff = (Sheepuff)entity;
        Head.Y = HeadHeight + sheepuff.GetHeadDrop(partialTicks) * HeadDrop;
        _headPitch = sheepuff.GetHeadPitch(partialTicks);
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity,
            skinAdjustments);
        Head.XRot = _headPitch;
    }
}
